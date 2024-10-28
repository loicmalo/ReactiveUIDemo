using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUIDemo.Common.Exceptions;

namespace ReactiveUIDemo.Common.Extensions
{
    public static class SubscribeSafeExtensions
    {
        [SuppressMessage("ReSharper", "ExplicitCallerInfoArgument")]
        public static IDisposable SubscribeSafe<TObservableType>(
            this IObservable<TObservableType> @this,
            [CallerMemberName]string callerMemberName = null,
            [CallerFilePath]string callerFilePath = null,
            [CallerLineNumber]int callerLineNumber = 0)
            => SubscribeSafe(@this, _ => { }, callerMemberName, callerFilePath, callerLineNumber);

        [SuppressMessage("ReSharper", "ExplicitCallerInfoArgument")]
        public static IDisposable SubscribeSafe<TObservableType>(
            this IObservable<TObservableType> @this,
            Action<TObservableType> onNext,
            [CallerMemberName]string callerMemberName = null,
            [CallerFilePath]string callerFilePath = null,
            [CallerLineNumber]int callerLineNumber = 0)
        {
            return @this.Subscribe(
                (x) => onNext(x), 
                exception => RxApp.DefaultExceptionHandler.OnNext(new ExceptionWithContext(exception, callerMemberName, callerFilePath, callerLineNumber))
                );
        }
    }
}