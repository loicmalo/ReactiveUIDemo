using System;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using JetBrains.Annotations;
using ReactiveUI;

namespace ReactiveUIDemo.Common.Extensions
{
    /// <summary>
    /// Extensions for <see cref="IViewFor{TViewModel}"/>
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public static class IViewForViewModelExtensions
    {
        /// <summary>
        /// Observe the changes on the ViewModel of a view.
        /// Producing a CompositeDisposable per change that will be disposed at the next value change or if the observable is disposed.
        /// </summary>
        /// <typeparam name="TViewModel">The type of ViewModel.</typeparam>
        /// <param name="view">The view to observe the ViewModel changes on.</param>
        /// <returns>An observable with the <typeparamref name="TViewModel"/>  value and a <see cref="CompositeDisposable"/> in a tuple.</returns>
        [NotNull] public static IObservable<(TViewModel ViewModel, CompositeDisposable Disposables)> WhenViewModelChanged<TViewModel>([NotNull] this IViewFor<TViewModel> view)
            where TViewModel : class
        {
            // The SerialDisposable will be disposed when the observable is disposed.
            return Observable.Using(static () => new SerialDisposable(),
                serialDisposable => view
                    .WhenAnyValue(static v => v.ViewModel)
                    .Select(viewModel =>
                    {
                        // Creating a new CompositeDisposable for the new viewModel value and keeping it in the SerialDisposable for next change or dispose.
                        var compositeDisposable = new CompositeDisposable();
                        serialDisposable.Disposable = compositeDisposable;

                        return (viewModel, compositeDisposable);
                    }));
        }

        /// <summary>
        /// Subscribe to a IObservable&lt;(TViewModel, CompositeDisposable)&gt; with a convenient onNext action deconstructing the tuple.
        /// </summary>
        /// <typeparam name="TViewModel">The type of ViewModel.</typeparam>
        /// <param name="source">Observable sequence to subscribe to.</param>
        /// <param name="onNext">Action to invoke for each element in the observable sequence.</param>
        /// <returns><see cref="IDisposable"/> object used to unsubscribe from the observable sequence.</returns>
        [NotNull] public static IDisposable Subscribe<TViewModel>([NotNull] this IObservable<(TViewModel ViewModel, CompositeDisposable Disposables)> source, [NotNull] Action<TViewModel, CompositeDisposable> onNext)
            where TViewModel : class
        {
            return source.Subscribe(o => onNext(o.ViewModel, o.Disposables));
        }
    }

}