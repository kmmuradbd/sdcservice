using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using sdctool.msgItems;

namespace sdctool
{
   public interface Isdcservice
    {
       string getDeviceIP(string SDCSN);
       bool SendConnection(string ip);
       invoiceRes.dataItems doInvoice(List<ItemData> itmdata, string cashierId, string mobileno, string ip);
       creditNoteRes.dataItems doCreditNote(string sInvoicNo, string custmobileno, List<ItemCreditData> itmdata, string cashierId, string ip);
       CreateXRes.dataItems doCreateXReport(string ip, string cashierId);
       queryXRes.dataItems doQueryX(DateTime fromdate, DateTime todate, string cashierId, int iOffset, string ip);
       queryZRes.dataItems doQueryZ(DateTime fromdate, DateTime todate, string cashierid, int iOffset, string ip);
    }
}
