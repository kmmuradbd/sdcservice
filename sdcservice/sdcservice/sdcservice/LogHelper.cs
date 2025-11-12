using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace sdctool
{
    class LogHelper
    {
        public class FlashLogMessage
        {
            public string sHead;
            public string sData;
        }
        private static readonly ConcurrentQueue<FlashLogMessage> _que = new ConcurrentQueue<FlashLogMessage>();
        private static readonly ManualResetEvent _mre = new ManualResetEvent(false);
        private static bool mRunFlag = false;
        private static string mTag = " [log] ";

        public static void Save(string sTag, string message)
        {
            FlashLogMessage mes = new FlashLogMessage();
            mes.sHead = DateTime.Now.ToString("yyyyMMdd HHmmss");
            mes.sData = " [" + sTag + "] " + message;
            _que.Enqueue(mes);

            _mre.Set();
        }

        public static void Log(string sTag, string msg)
        {
            string logPath = System.AppDomain.CurrentDomain.BaseDirectory + "\\log\\";
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            using (FileStream stream = new FileStream(logPath + DateTime.Now.ToString("yyyyMMdd") + ".txt", FileMode.OpenOrCreate | FileMode.Append))
            using (StreamWriter writer = new StreamWriter(stream))
            {
                writer.WriteLine(DateTime.Now.ToString("yyyyMMdd HHmmss") + sTag + msg);
            }
        }

        public static void Register()
        {
            mRunFlag = true;
            Thread t = new Thread(new ThreadStart(WriteLog));
            t.IsBackground = false;
            t.Start();
            Log(mTag, "log thread start.");
        }

        public static void UnRegister()
        {
            mRunFlag = false;
            _mre.Set();
        }


        private static void WriteLog()
        {
            string logPath = System.AppDomain.CurrentDomain.BaseDirectory + "\\log\\";
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            while (mRunFlag)
            {
                _mre.WaitOne();

                FlashLogMessage msg;
                while (_que.Count > 0 && _que.TryDequeue(out msg))
                {
                    using (FileStream stream = new FileStream(logPath + DateTime.Now.ToString("yyyyMMdd") + ".txt", FileMode.OpenOrCreate | FileMode.Append))
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        writer.WriteLine(msg.sHead + msg.sData);
                    }

                }

                _mre.Reset();
                Thread.Sleep(1);
            }
            Log(mTag, "log thread stop.");
        }
    }
}
