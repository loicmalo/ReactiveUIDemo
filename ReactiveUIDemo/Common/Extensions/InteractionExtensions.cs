using System;
using System.Reactive;
using ReactiveUI;

namespace ReactiveUIDemo.Common.Extensions
{
    public static class InteractionExtensions
    {
        /// <summary>
        /// Handles an interaction and asynchronously returns the result.
        /// </summary>
        /// <param name="interaction">The interaction</param>
        /// <returns>An observable that ticks when the interaction completes.</returns>
        public static IObservable<TResult> Handle<TResult>(this Interaction<Unit, TResult> interaction) => interaction.Handle(Unit.Default);

        /// <summary>
        /// Registers a synchronous interaction handler always handling the interaction.
        /// </summary>
        /// <param name="interaction">The interaction to handle</param>
        /// <param name="handler">The handler of this interaction</param>
        /// <returns>A disposable which, when disposed, will unregister the handler.</returns>
        public static IDisposable RegisterHandler(this Interaction<Unit, Unit> interaction, Action handler)
        {
            return interaction.RegisterHandler(context =>
            {
                handler();
                context.SetOutput(Unit.Default);
            });
        }

        /// <summary>
        /// Registers a synchronous interaction handler always handling the interaction.
        /// </summary>
        /// <param name="interaction">The interaction to handle</param>
        /// <param name="handler">The handler of this interaction</param>
        /// <returns>A disposable which, when disposed, will unregister the handler.</returns>
        public static IDisposable RegisterHandler<TInput>(this Interaction<TInput, Unit> interaction, Action<TInput> handler)
        {
            return interaction.RegisterHandler(context =>
            {
                handler(context.Input);
                context.SetOutput(Unit.Default);
            });
        }
    }
}
