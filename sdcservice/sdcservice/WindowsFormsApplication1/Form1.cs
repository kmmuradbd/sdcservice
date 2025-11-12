using QRCoder;
using sdctool;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Isdcservice sdc = new sdcservice();
            string DeviceSN = ConfigurationManager.AppSettings["DeviceSN"].ToString();
            string data = sdc.getDeviceIP(DeviceSN);
            MessageBox.Show(data.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            sdcservice sdc = new sdcservice();
            string DeviceSN = ConfigurationManager.AppSettings["ip"].ToString();
            bool data = sdc.SendConnection(DeviceSN);
            MessageBox.Show(data.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //List<ItemData> itemList = new List<ItemData>();

            //ItemData itenm = new ItemData();

            //itenm.Name = "Test";// "A0001";
            //itenm.Code = "1111";
            //itenm.sd = "13701";// "apple";
            //itenm.vat = "13352";
            //itenm.price = "10";
            //itenm.qty = "1";// "13701";

            //itemList.Add(itenm);

            //string ip = ConfigurationManager.AppSettings["ip"].ToString();
            //sdcservice sdcService = new sdcservice();
            //var data = sdcService.doInvoice(itemList, "11", "01917343357", ip);

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode("https://efdnbr.gov.bd/verify?param=A02222800028.001925MNEBFEJ001.pGZZx6ZigL4%2BAqw229oVK%2FQzSF63IbY0xJTy8OonWk%2BC5OA6VmVALZ3lPWNqjofH", QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(20);

       // https://efdnbr.gov.bd/verify?param=A02222800028.001925MNEBFEJ001.pGZZx6ZigL4%2BAqw229oVK%2FQzSF63IbY0xJTy8OonWk%2BC5OA6VmVALZ3lPWNqjofH


            pictureBox1.Image = qrCodeImage;


           // MessageBox.Show(data.invoiceNo);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<ItemCreditData> itemList = new List<ItemCreditData>();

            ItemCreditData itenm = new ItemCreditData();


            itenm.code = "1111";
            itenm.qty = "1";// "13701";

            itemList.Add(itenm);

            string ip = ConfigurationManager.AppSettings["ip"].ToString();
            sdcservice sdcService = new sdcservice();
            var data = sdcService.doCreditNote("000120CIJHUJT126", "01917343357", itemList, "11", ip);
            MessageBox.Show(data.invoiceNo);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string ip = ConfigurationManager.AppSettings["ip"].ToString();
            sdcservice sdcService = new sdcservice();
            var data = sdcService.doCreateXReport(ip,"11");
            MessageBox.Show(data.msg);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string ip = ConfigurationManager.AppSettings["ip"].ToString();
            sdcservice sdcService = new sdcservice();
            DateTime dd=Convert.ToDateTime("2021-01-01");
            DateTime dt=Convert.ToDateTime("2021-05-10");
            var data = sdcService.doQueryX(dd,dt,"11",0,ip);
            MessageBox.Show(data.msg);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string ip = ConfigurationManager.AppSettings["ip"].ToString();
            sdcservice sdcService = new sdcservice();
            DateTime dd = Convert.ToDateTime("2021-01-01");
            DateTime dt = Convert.ToDateTime("2021-05-10");
            var data = sdcService.doQueryZ(dd, dt, "11", 0, ip);
            MessageBox.Show(data.msg);
        }
    }
}
