using System;

namespace ReactiveUIDemo.Common.Exceptions
{
    public class ExceptionWithTimeStampModel
    {
        public Exception Exception { get; }
        public DateTime TimeStamp { get; }

        public ExceptionWithTimeStampModel(Exception ex)
        {
            this.Exception = ex;
            this.TimeStamp = DateTime.Now;
        }
    }
}