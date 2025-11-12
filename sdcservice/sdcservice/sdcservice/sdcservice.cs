using sdctool.msgItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace sdctool
{
    public class sdcservice : Isdcservice
    {
        #region Global

        private static byte[] m_keyByte;
        static Dictionary<string, string> devMap = new Dictionary<string, string>();
        static int UDPport = 6666;
        static int TCPPort = 6660;
        private static SynchronizationContext mainThreadSynContext;
        static msgItems.invoiceRes.dataItems _invoice = new msgItems.invoiceRes.dataItems();
        static msgItems.creditNoteRes.dataItems _creditNot = new msgItems.creditNoteRes.dataItems();
        static msgItems.CreateXRes.dataItems _createCreditNote = new msgItems.CreateXRes.dataItems();
        static msgItems.queryXRes.dataItems _doQueryXReport = new msgItems.queryXRes.dataItems();
        static msgItems.queryZRes.dataItems __doQueryZReport = new msgItems.queryZRes.dataItems();
        watchHelper watcher = new watchHelper();
        watchHelper watcher2 = new watchHelper();
        private cryptHelp m_cryptHelp = new cryptHelp();
        private tcpHelp m_tcpHelp = new tcpHelp();
        private paramTCP m_tcpParam = new paramTCP();
        static List<string> _message;
        private static int m_iOffset = 0;
        private static bool _isinvoiceReturn = false;


        public delegate bool InvoiceCallBack(bool isinvoiceReturn);
        static bool IsInvoiceResponse(bool isinvoiceReturn)
        {
            _isinvoiceReturn = isinvoiceReturn;
            return _isinvoiceReturn;
        }

        #endregion

        #region Method
        private string getKey(string data)
        {
            string strMD5 = m_cryptHelp.GenerateMD5(data).ToUpper();
            string strSHA256 = m_cryptHelp.sha256(strMD5);
            return strSHA256;
        }

        private int findDev(string msg, int port)
        {
            int iCount = 1;
            for (int i = 0; i < iCount; i++)
            {
                paramSend param = new paramSend();
                param.port = port;
                param.msg = msg;
                Thread workthread = new Thread(new ParameterizedThreadStart(sendMsgUDP));
                workthread.Start(param);
                // Delay(500);
                Task.Delay(500).Wait();
            }
            return 0;
        }

        private void sendMsgUDP(object obj)
        {
            paramSend param = (paramSend)obj;
            udpHelp.sendMsg(param.msg, param.port, recvFunUDP);//udpHelp.cs
        }

        private int recvFunUDP(int iRet, string strRt)
        {
            if (0 == iRet)
            {
                string strMsg = m_cryptHelp.AesDecrypt(strRt, m_keyByte);
                string[] sArray = strMsg.Split('|');
                addDev(sArray[3] + "_" + sArray[2], sArray[1]);
            }
            else
            {
            }
            return 0;
        }

        private void addDev(string strKey, string data)
        {
            if (!devMap.ContainsKey(strKey))
            {
                devMap.Add(strKey, data);
            }
        }

        private byte[] packSendData(string strSrc)
        {
            string strKey = getKey("123456");
            m_keyByte = m_cryptHelp.HexStringToByteArray(strKey);
            string strRet = m_cryptHelp.AesEncrypt(strSrc, m_keyByte);

            string sSend = string.Format("{0:D6}", strRet.Length) + strRet;


            return Encoding.UTF8.GetBytes(sSend);
        }

        private string parseRecvData(string strRt)
        {
            string strKey = getKey("123456");
            string sData = "";
            m_keyByte = m_cryptHelp.HexStringToByteArray(strKey);
            sData = strRt.Substring(6, strRt.Length - 6);
            string strMsg = m_cryptHelp.AesDecrypt(sData, m_keyByte);
            return strMsg;
        }

        #endregion

      public string getDeviceIP(string SDCSN)
      {
          watcher.begin("find sdc.");

          string returnval = null;
          string ip = null;
          string strKey = getKey("SZZT002197");
          string strSrc = "SZZT|SN12323";//variable

          m_keyByte = m_cryptHelp.HexStringToByteArray(strKey);
          string strRet = m_cryptHelp.AesEncrypt(strSrc, m_keyByte);

          findDev(strRet, UDPport);

          if (devMap.Count == 0)
          {
              returnval = "not find sdc dev, pls check network.";
              //return "0";//device not found
          }
          else
          {
              bool flag = false;
              foreach (KeyValuePair<string, string> dev in devMap)
              {
                  if (SDCSN == dev.Key.Split('_')[0])
                  {
                      ip = dev.Value;
                      flag = true;
                  }
              }

              if (!flag)
              {
                  returnval = "Your deviceSN :" + SDCSN + " not found in device list";
              }
              else
              {
                  returnval = ip;

              }
          }

          watcher.end();
            return returnval;
      }

      public bool SendConnection(string ip)
      {
          bool conn = m_tcpHelp.SendConnectionNew(ip);
            if (conn == true)
            {
                m_tcpHelp.closeClient();
                return true;
            }
            else
            {
                m_tcpHelp.closeClient();
                return false;
            }
      }

      #region Invoice
      public invoiceRes.dataItems doInvoice(List<ItemData> itmdata, string cashierId, string mobileno, string ip)
      {
          watcher.begin("doInvoice");

          _isinvoiceReturn = false;
          _message = new List<string>();
          m_tcpParam.ip = ip;
          msgItems.invoiceReq param = new msgItems.invoiceReq();
          param.cashierID = cashierId;
          param.checkCode = "5AEAD1D3D154FE1D39836A37023663DF9BE0DFEF9398EBD4141AA0A0A9DA07F3";
          msgItems.invoiceReq.dataItems dataItem = new msgItems.invoiceReq.dataItems();
          dataItem.buyerInfo = mobileno;
          dataItem.currency_code = "BDT";
          dataItem.payType = "PAYTYPE_CASH";
          dataItem.taskID = Guid.NewGuid().ToString("N");
         // dataItem.mode = "TRAINING";
          //dataItem.mode = "PRODUCTION";


          List<msgItems.invoiceReq.GoodsInfoItem> goodsInfo = new List<msgItems.invoiceReq.GoodsInfoItem>();
          foreach (var itm in itmdata)
          {
              msgItems.invoiceReq.GoodsInfoItem goodItem = new msgItems.invoiceReq.GoodsInfoItem();
              goodItem.code = itm.Code;
              goodItem.item = itm.Name;
              goodItem.qty = itm.qty;
              goodItem.price = itm.price;
              goodItem.sd_category = itm.sd;
              goodItem.vat_category = itm.vat;
              goodsInfo.Add(goodItem);
          }
          dataItem.goodsInfo = goodsInfo;

          param.data = JsonHelper.SerializeObjct(dataItem);
          param.type = "SDCA0000";
          param.checkCode = m_cryptHelp.sha256(param.data).ToLower();

          mainThreadSynContext = SynchronizationContext.Current;
          Thread workthread = new Thread(new ParameterizedThreadStart(invoiceThread));

          workthread.Start(param);

          while (!_isinvoiceReturn)
          {
              if (_message.Count > 0)
              {
                  return _invoice;
              }

          }


          return _invoice;
      }

      private void invoiceThread(object obj)
      {
          msgItems.invoiceReq param = (msgItems.invoiceReq)obj;
          string strSrc = JsonHelper.SerializeObjct(param);
          byte[] data = packSendData(strSrc);
          m_tcpParam.port = TCPPort;

          if (!m_tcpHelp.SendConnection(m_tcpParam.ip, m_tcpParam.port, invoiceThreadRespon))
          {
              string msg = "connect tcp server fail. ip = " + m_tcpParam.ip + " port = " + m_tcpParam.port;
              return;
          }
          m_tcpHelp.Send(data, data.Length);
      }

      private int invoiceThreadRespon(int iRet, string strRt)
      {
          watcher.end();
          threadStatus rt = new threadStatus();
          rt.status = iRet;
          rt.message = strRt;
          _invoice = OnEndInvoiceThread(rt);
          return 0;
      }

      private msgItems.invoiceRes.dataItems OnEndInvoiceThread(object state)
      {
          m_tcpHelp.closeClient();
          threadStatus rt = (threadStatus)state;
          if (0 == rt.status)
          {
              string strMsg = parseRecvData(rt.message);
              msgItems.invoiceRes resMsg = (msgItems.invoiceRes)JsonHelper.JsonConvertObject<msgItems.invoiceRes>(strMsg);

              watcher2.end();

              if (!string.Equals(resMsg.checkCode, m_cryptHelp.sha256(resMsg.data).ToLower()))
              {
                  _invoice = new msgItems.invoiceRes.dataItems()
                  {
                      msg = resMsg.msg,
                      code = resMsg.code
                  };
              }
             else if (globalHelp.SUCCESS != resMsg.code)
              {
                  _invoice = new msgItems.invoiceRes.dataItems()
                  {
                      msg = resMsg.msg,
                      code = resMsg.code
                  };
              }
              else
              {

                  msgItems.invoiceRes.dataItems data = (msgItems.invoiceRes.dataItems)JsonHelper.JsonConvertObject<msgItems.invoiceRes.dataItems>(resMsg.data);

                  _invoice = new msgItems.invoiceRes.dataItems()
                  {
                      amount = data.amount,
                      approvalCode = data.approvalCode,
                      seller_addr = data.seller_addr,
                      rateDetAmt = data.rateDetAmt,
                      sdAmount = data.sdAmount,
                      taxAmount = data.taxAmount,
                      totalAmount = data.totalAmount,
                      client_invoice_datetime = data.client_invoice_datetime,
                      bin = data.bin,
                      invoiceCount = data.invoiceCount,
                      invoiceNo = data.invoiceNo,
                      payType = data.payType,
                      qrCode = data.qrCode,
                      rateDetV = data.rateDetV,
                      seller_name = data.seller_name,
                      terminal = data.terminal,
                      goodsInfo = data.goodsInfo,
                      msg = resMsg.msg,
                      code = resMsg.code
                  };
              }

              var isCallBack = new InvoiceCallBack(IsInvoiceResponse);
              isCallBack(true);

          }
          return _invoice;
      }


      #endregion

      #region Create Credit Note
      public creditNoteRes.dataItems doCreditNote(string sInvoicNo, string custmobileno, List<ItemCreditData> itmdata, string cashierId, string ip)
      {
          _isinvoiceReturn = false;
          _message = new List<string>();
          m_tcpParam.ip = ip;
          msgItems.creditNoteReq param = new msgItems.creditNoteReq();
          param.cashierID = cashierId;
          param.checkCode = "5AEAD1D3D154FE1D39836A37023663DF9BE0DFEF9398EBD4141AA0A0A9DA07F3";
          msgItems.creditNoteReq.dataItems dataItem = new msgItems.creditNoteReq.dataItems();

          dataItem.invoiceNo = sInvoicNo;
          dataItem.mobile = custmobileno;
          dataItem.taskID = Guid.NewGuid().ToString("N");

          List<msgItems.creditNoteReq.GoodsInfoItem> goodsInfo = new List<msgItems.creditNoteReq.GoodsInfoItem>();

          foreach (var item in itmdata)
          {
              msgItems.creditNoteReq.GoodsInfoItem goodItem = new msgItems.creditNoteReq.GoodsInfoItem();
              goodItem.code = item.code;// "A0001";
              goodItem.qty = item.qty;
              goodsInfo.Add(goodItem);
          }

          dataItem.goodsInfo = goodsInfo;



          param.data = JsonHelper.SerializeObjct(dataItem);
          param.type = "SDCA0014";
          param.checkCode = m_cryptHelp.sha256(param.data).ToLower();

          mainThreadSynContext = SynchronizationContext.Current;
          Thread workthread = new Thread(new ParameterizedThreadStart(CreditNoteThread));
          workthread.Start(param);

          while (!_isinvoiceReturn)
          {
              if (_message.Count > 0)
              {
                  return _creditNot;
              }

          }

          return _creditNot;
      }
      private void CreditNoteThread(object obj)
      {
          msgItems.creditNoteReq param = (msgItems.creditNoteReq)obj;
          string strSrc = JsonHelper.SerializeObjct(param);
          byte[] data = packSendData(strSrc);
          m_tcpParam.port = TCPPort;
          if (!m_tcpHelp.SendConnection(m_tcpParam.ip, m_tcpParam.port, CreditNoteThreadRespon))
          {
              string msg = "connect tcp server fail. ip = " + m_tcpParam.ip + " port = " + m_tcpParam.port;
              return;
          }
          m_tcpHelp.Send(data, data.Length);
      }

      private int CreditNoteThreadRespon(int iRet, string strRt)
      {
          threadStatus rt = new threadStatus();
          rt.status = iRet;
          rt.message = strRt;
          // mainThreadSynContext.Post(new SendOrPostCallback(OnEndCreditNoteThread), rt);
          _creditNot = OnEndCreditNoteThread(rt);
          return 0;
      }

      private msgItems.creditNoteRes.dataItems OnEndCreditNoteThread(object state)
      {
          m_tcpHelp.closeClient();
          threadStatus rt = (threadStatus)state;
          if (0 == rt.status)
          {
              string strMsg = parseRecvData(rt.message);
              msgItems.creditNoteRes resMsg = (msgItems.creditNoteRes)JsonHelper.JsonConvertObject<msgItems.creditNoteRes>(strMsg);
              string strData = JsonHelper.SerializeObjct(resMsg.data);

              //if (!string.Equals(resMsg.checkCode, m_cryptHelp.sha256(resMsg.data).ToLower()))
              //{
              //    return;
              //}
              //if (globalHelp.SUCCESS != resMsg.code)
              //{
              //    return;
              //}

              msgItems.creditNoteRes.dataItems data = (msgItems.creditNoteRes.dataItems)JsonHelper.JsonConvertObject<msgItems.creditNoteRes.dataItems>(resMsg.data);
              data.msg = resMsg.msg;
              data.code = resMsg.code;

              _creditNot = data;

              var isCallBack = new InvoiceCallBack(IsInvoiceResponse);
              isCallBack(true);

          }
          return _creditNot;
      }

      #endregion

      #region Create X Report
      public CreateXRes.dataItems doCreateXReport(string ip, string cashierId)
      {
          _isinvoiceReturn = false;
          _message = new List<string>();
          m_tcpParam.ip = ip;
          msgItems.CreateXReq param = new msgItems.CreateXReq();
          param.cashierID = cashierId;
          param.checkCode = "5AEAD1D3D154FE1D39836A37023663DF9BE0DFEF9398EBD4141AA0A0A9DA07F3";

          param.data = "SDCA0006";
          param.type = "SDCA0006";
          param.checkCode = m_cryptHelp.sha256(param.data).ToLower();

          mainThreadSynContext = SynchronizationContext.Current;
          Thread workthread = new Thread(new ParameterizedThreadStart(CreditXThread));
          workthread.Start(param);

          while (!_isinvoiceReturn)
          {
              if (_message.Count > 0)
              {
                  return _createCreditNote;
              }

          }
          return _createCreditNote;
      }

      private void CreditXThread(object obj)
      {
          msgItems.CreateXReq param = (msgItems.CreateXReq)obj;
          string strSrc = JsonHelper.SerializeObjct(param);
          byte[] data = packSendData(strSrc);
          m_tcpParam.port = TCPPort;
          if (!m_tcpHelp.SendConnection(m_tcpParam.ip, m_tcpParam.port, CreditXThreadRespon))
          {
              string msg = "connect tcp server fail. ip = " + m_tcpParam.ip + " port = " + m_tcpParam.port;
              return;
          }
          m_tcpHelp.Send(data, data.Length);
      }

      private int CreditXThreadRespon(int iRet, string strRt)
      {
          threadStatus rt = new threadStatus();
          rt.status = iRet;
          rt.message = strRt;
          //  mainThreadSynContext.Post(new SendOrPostCallback(OnEndCreditXThread), rt);
          _createCreditNote = OnEndCreditXThread(rt);
          return 0;
      }

      private msgItems.CreateXRes.dataItems OnEndCreditXThread(object state)
      {
          m_tcpHelp.closeClient();
          threadStatus rt = (threadStatus)state;
          if (0 == rt.status)
          {
              string strMsg = parseRecvData(rt.message);
              msgItems.CreateXRes resMsg = (msgItems.CreateXRes)JsonHelper.JsonConvertObject<msgItems.CreateXRes>(strMsg);
              //if (!string.Equals(resMsg.checkCode, m_cryptHelp.sha256(resMsg.data).ToLower()))
              //{
              //    return;
              //}
              //if (globalHelp.SUCCESS != resMsg.code)
              //{
              //    return;
              //}
              msgItems.CreateXRes.dataItems data = (msgItems.CreateXRes.dataItems)JsonHelper.JsonConvertObject<msgItems.CreateXRes.dataItems>(resMsg.data);

              data.msg = resMsg.msg;
              data.code = resMsg.code;

              _createCreditNote = data;
              var isCallBack = new InvoiceCallBack(IsInvoiceResponse);
              isCallBack(true);
          }

          return _createCreditNote;
      }
      #endregion

      #region Query X Report
      public queryXRes.dataItems doQueryX(DateTime fromdate, DateTime todate, string cashierId, int iOffset, string ip)
      {
          _isinvoiceReturn = false;
          _message = new List<string>();
          m_tcpParam.ip = ip;
          msgItems.queryXReq param = new msgItems.queryXReq();
          param.cashierID = cashierId;
          param.checkCode = "5AEAD1D3D154FE1D39836A37023663DF9BE0DFEF9398EBD4141AA0A0A9DA07F3";
          msgItems.queryXReq.dataItems dataItem = new msgItems.queryXReq.dataItems();
          string fromDate = String.Format("{0:yyyyMMdd}", fromdate);
          string toDate = String.Format("{0:yyyyMMdd}", todate);
          dataItem.startDate = fromDate;
          dataItem.endDate = toDate;
          dataItem.limit = "10";
          dataItem.offset = iOffset.ToString();

          param.data = JsonHelper.SerializeObjct(dataItem);
          param.type = "SDCA0007";
          param.checkCode = m_cryptHelp.sha256(param.data).ToLower();

          mainThreadSynContext = SynchronizationContext.Current;
          Thread workthread = new Thread(new ParameterizedThreadStart(QueryXThread));
          workthread.Start(param);

          while (!_isinvoiceReturn)
          {
              if (_message.Count > 0)
              {
                  return _doQueryXReport;
              }

          }

          return _doQueryXReport;
      }
      private void QueryXThread(object obj)
      {
          msgItems.queryXReq param = (msgItems.queryXReq)obj;
          string strSrc = JsonHelper.SerializeObjct(param);
          byte[] data = packSendData(strSrc);
          m_tcpParam.port = TCPPort;
          if (!m_tcpHelp.SendConnection(m_tcpParam.ip, m_tcpParam.port, QueryXThreadRespon))
          {
              string msg = "connect tcp server fail. ip = " + m_tcpParam.ip + " port = " + m_tcpParam.port;
              return;
          }
          m_tcpHelp.Send(data, data.Length);
      }
      private int QueryXThreadRespon(int iRet, string strRt)
      {
          threadStatus rt = new threadStatus();
          rt.status = iRet;
          rt.message = strRt;
          //  mainThreadSynContext.Post(new SendOrPostCallback(OnEndQueryXThread), rt);
          _doQueryXReport = OnEndQueryXThread(rt);
          return 0;
      }
      private msgItems.queryXRes.dataItems OnEndQueryXThread(object state)
      {
          m_tcpHelp.closeClient();
          threadStatus rt = (threadStatus)state;
          if (0 == rt.status)
          {
              string strMsg = parseRecvData(rt.message);
              msgItems.queryXRes resMsg = (msgItems.queryXRes)JsonHelper.JsonConvertObject<msgItems.queryXRes>(strMsg);
              //if (!string.Equals(resMsg.checkCode, m_cryptHelp.sha256(resMsg.data).ToLower()))
              //{
              //    return;
              //}
              //if (globalHelp.SUCCESS != resMsg.code)
              //{
              //    return;
              //}
              msgItems.queryXRes.dataItems data = (msgItems.queryXRes.dataItems)JsonHelper.JsonConvertObject<msgItems.queryXRes.dataItems>(resMsg.data);
              //for (int i = 0; i < data.list.Count; i++)
              //{
              //    msgItems.queryXRes.ListItem item = data.list[i];

              //}
              data.msg = resMsg.msg;
              data.code = resMsg.code;
              _doQueryXReport = data;
              //m_iOffset += data.list.Count;
              //if (m_iOffset < int.Parse(data.total))
              //{
              //    _doQueryXReport= doQueryX(fromDate, toDate, m_iOffset, paramTCP.ip);
              //}
              var isCallBack = new InvoiceCallBack(IsInvoiceResponse);
              isCallBack(true);
          }

          return _doQueryXReport;
      }
      #endregion

      #region Query Z Report
      public queryZRes.dataItems doQueryZ(DateTime fromdate, DateTime todate, string cashierid, int iOffset, string ip)
      {
          _isinvoiceReturn = false;
          _message = new List<string>();
          m_tcpParam.ip = ip;
          msgItems.queryZReq param = new msgItems.queryZReq();
          param.cashierID = cashierid;
          param.checkCode = "5AEAD1D3D154FE1D39836A37023663DF9BE0DFEF9398EBD4141AA0A0A9DA07F3";
          msgItems.queryZReq.dataItems dataItem = new msgItems.queryZReq.dataItems();
          string fromDate = String.Format("{0:yyyyMMdd}", fromdate);
          string toDate = String.Format("{0:yyyyMMdd}", todate);
          dataItem.startDate = fromDate;
          dataItem.endDate = toDate;
          dataItem.limit = "10";
          dataItem.offset = iOffset.ToString();

          param.data = JsonHelper.SerializeObjct(dataItem);
          param.type = "SDCA0008";
          param.checkCode = m_cryptHelp.sha256(param.data).ToLower();

          mainThreadSynContext = SynchronizationContext.Current;
          Thread workthread = new Thread(new ParameterizedThreadStart(QueryZThread));
          workthread.Start(param);
          while (!_isinvoiceReturn)
          {
              if (_message.Count > 0)
              {
                  return __doQueryZReport;
              }

          }

          return __doQueryZReport;
      }

      private void QueryZThread(object obj)
      {
          msgItems.queryZReq param = (msgItems.queryZReq)obj;
          string strSrc = JsonHelper.SerializeObjct(param);
          byte[] data = packSendData(strSrc);
          m_tcpParam.port = TCPPort;
          if (!m_tcpHelp.SendConnection(m_tcpParam.ip, m_tcpParam.port, QueryZThreadRespon))
          {
              string msg = "connect tcp server fail. ip = " + m_tcpParam.ip + " port = " + m_tcpParam.port;
              return;
          }
          m_tcpHelp.Send(data, data.Length);
      }

      private int QueryZThreadRespon(int iRet, string strRt)
      {
          threadStatus rt = new threadStatus();
          rt.status = iRet;
          rt.message = strRt;
          //  mainThreadSynContext.Post(new SendOrPostCallback(OnEndQueryZThread), rt);
          __doQueryZReport = OnEndQueryZThread(rt);
          return 0;
      }

      private msgItems.queryZRes.dataItems OnEndQueryZThread(object state)
      {
          m_tcpHelp.closeClient();
          threadStatus rt = (threadStatus)state;
          if (0 == rt.status)
          {
              string strMsg = parseRecvData(rt.message);
              msgItems.queryZRes resMsg = (msgItems.queryZRes)JsonHelper.JsonConvertObject<msgItems.queryZRes>(strMsg);
              //if (!string.Equals(resMsg.checkCode, m_cryptHelp.sha256(resMsg.data).ToLower()))
              //{
              //    return;
              //}
              //if (globalHelp.SUCCESS != resMsg.code)
              //{
              //    return;
              //}
              msgItems.queryZRes.dataItems data = (msgItems.queryZRes.dataItems)JsonHelper.JsonConvertObject<msgItems.queryZRes.dataItems>(resMsg.data);
              //for (int i = 0; i < data.list.Count; i++)
              //{
              //    msgItems.queryZRes.ListItem item = data.list[i];
              //}
              data.msg = resMsg.msg;
              data.code = resMsg.code;

              __doQueryZReport = data;
              m_iOffset += data.list.Count;
              //if (m_iOffset < int.Parse(data.total))
              //{
              //    __doQueryZReport= doQueryZ(fromDate, toDate, m_iOffset, paramTCP.ip);
              //}
              var isCallBack = new InvoiceCallBack(IsInvoiceResponse);
              isCallBack(true);
          }

          return __doQueryZReport;
      }
      #endregion
    }
}
