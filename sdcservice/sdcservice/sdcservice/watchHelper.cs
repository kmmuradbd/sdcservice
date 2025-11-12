using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sdctool
{
    class watchHelper
    {
        private System.DateTime beginTime;
        private StringBuilder mTag = new StringBuilder(256);
        public void begin(string sTag)
        {
            mTag.Clear();
            mTag.Append(sTag);
            beginTime = System.DateTime.Now;
            LogHelper.Save(mTag.ToString(), "begin " + beginTime.ToString("yyyyMMddHHmmssfff"));
        }
        public void end()
        {
            System.DateTime endTime = System.DateTime.Now;
            LogHelper.Save(mTag.ToString(), "end " + endTime.ToString("yyyyMMddHHmmssfff"));
            System.TimeSpan ts = endTime - beginTime;
            LogHelper.Save(mTag.ToString(), "used " + ts.Milliseconds + "ms.");
        }
    }
}
