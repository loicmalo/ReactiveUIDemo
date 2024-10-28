using System;
using System.Globalization;
using System.Reactive.Linq;
using JetBrains.Annotations;
using Splat;

namespace ReactiveUIDemo.Common.Extensions
{
    public static class ObservableLogExtensions
    {
        /// <summary>
        /// The log method provided by ReactiveUI logs as information, which is polluting seq
        /// Logging on an observable is never intended to be something else than debugging
        /// so we provide this method to only log as debug
        /// </summary>
        [NotNull] public static IObservable<T> LogDebug<T, TObj>(
            [NotNull] this IObservable<T> @this,
            [NotNull] TObj logObject,
            [CanBeNull] string message = null,
            [CanBeNull] Func<T, string> stringifier = null)
            where TObj : IEnableLogger
        {
            message ??= string.Empty;

            if (stringifier is not null)
            {
                return @this.Do(
                    x => logObject.Log().Debug(CultureInfo.InvariantCulture, "{0} OnNext: {1}", message, stringifier(x)),
                    ex => logObject.Log().Warn(ex, message + " OnError"),
                    () => logObject.Log().Debug(CultureInfo.InvariantCulture, "{0} OnCompleted", message));
            }

            return @this.Do(
                x => logObject.Log().Debug(CultureInfo.InvariantCulture, "{0} OnNext: {1}", message, x),
                ex => logObject.Log().Warn(ex, message + " OnError"),
                () => logObject.Log().Debug(CultureInfo.InvariantCulture, "{0} OnCompleted", message));
        }
    }
}
