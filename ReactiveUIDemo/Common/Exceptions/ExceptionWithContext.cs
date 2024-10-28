using System;
using System.Runtime.CompilerServices;

namespace ReactiveUIDemo.Common.Exceptions
{
    public class ExceptionWithContext : Exception
    {
        public string MemberName { get; }
        public string FilePath { get; }
        public int LineNumber { get; }

        public ExceptionWithContext(Exception exception,
                [CallerMemberName]string callerMemberName = null,
                [CallerFilePath]string callerFilePath = null,
                [CallerLineNumber]int callerLineNumber = 0)
            : base(exception.Message, exception)
        {
            MemberName = callerMemberName;
            FilePath = callerFilePath;
            LineNumber = callerLineNumber;
        }
    }
}