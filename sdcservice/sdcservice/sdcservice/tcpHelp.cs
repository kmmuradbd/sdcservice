using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace sdctool
{
    class tcpHelp
    {
        public Socket tcpClientObj;

        public delegate bool receiveDelegate(byte[] receiveData);
        //public event receiveDelegate receiveEvent;

        ManualResetEvent manualResetEvent = new ManualResetEvent(false);
        byte[] m_ReceiverByte = new byte[204800];
        public delegate int SomeFunWay(int iRet, string strRt);
        SomeFunWay m_callFun;

        public bool SendConnectionNew(string ip)
        {
            int port = 6660;
            IPAddress ipaddr = IPAddress.Parse(ip);

            tcpClientObj = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            bool bt = false;

            //do
            //{
            try
            {
                tcpClientObj.Connect(ipaddr, port);
                bt = true;
            }
            catch (Exception)
            {
                bt = false;
            }
            return bt;

            //} while (bt);
            //try
            //{
            //    SocketAsyncEventArgs args = new SocketAsyncEventArgs();
            //    args.Completed += new System.EventHandler<SocketAsyncEventArgs>(MyCompleted);

            //    args.SetBuffer(m_ReceiverByte, 0, m_ReceiverByte.Length);
            //    tcpClientObj.ReceiveAsync(args);


            //}
            //catch (Exception)
            //{
            //    return false;
            //}
            //return true;
        }

        public bool SendConnection(string ip, int port, SomeFunWay CBFun)
        {
            m_callFun = CBFun;
            IPAddress ipaddr = IPAddress.Parse(ip);

            tcpClientObj = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            bool bt = false;

            do
            {
                try
                {
                    tcpClientObj.Connect(ipaddr, port);
                    //if (!manualResetEvent.WaitOne(50))
                    //{
                    //    tcpClientObj.Connect(ipaddr, port);
                    //    bt = false;
                    //}
                    //else
                    //{
                    //    return false;
                    //}


                }
                catch (Exception ex)
                {
                    //bt = true;
                    m_callFun(-1, ex.Message);
                }


            } while (bt);
            try
            {
                SocketAsyncEventArgs args = new SocketAsyncEventArgs();
                args.Completed += new System.EventHandler<SocketAsyncEventArgs>(MyCompleted);

                args.SetBuffer(m_ReceiverByte, 0, m_ReceiverByte.Length);
                tcpClientObj.ReceiveAsync(args);


            }
            catch (Exception ex)
            {
                m_callFun(-1, ex.Message);
                return false;
            }
            return true;
        }
        private void MyCompleted(object sender, SocketAsyncEventArgs e)
        {
            Socket socket = sender as Socket;
            IPEndPoint client = (IPEndPoint)socket.RemoteEndPoint;
            string clientIp = client.Address.ToString();
            try
            {
                if (e.SocketError == System.Net.Sockets.SocketError.Success && e.BytesTransferred > 0)
                {

                    if (e.Buffer.Length > 0)
                    {
                        Byte[] team = new Byte[e.BytesTransferred];
                        Array.Copy(e.Buffer, team, e.BytesTransferred);
                        m_callFun(0, System.Text.Encoding.Default.GetString(team));
                        //receiveEvent(team);                                          
                    }
                }
                else
                {

                }
            }
            catch (Exception e1)
            {
                LogHelper.Save("MyCompleted", e1.Message);
            }
        }
        public void Send(byte[] by, int length)
        {
            if (tcpClientObj == null)
            {
                return;
            }
            if (tcpClientObj.Connected)
            {
                tcpClientObj.Send(by, length, SocketFlags.None);
            }
        }




        public void closeClient()
        {
            if (tcpClientObj.Connected)
            {
                tcpClientObj.Shutdown(SocketShutdown.Both);
                tcpClientObj.Close();
            }
        }
    }

    public class paramTCP
    {
        public string msg;
        public string ip;
        public int port;
    }
}
