using System.Windows;
using ReactiveUI;
using ReactiveUIDemo.Common.Helpers;

namespace ReactiveUIDemo.Common.Abstractions
{
    /// <summary>
    /// Handler dont hérite les vues voulant
    /// disposer du mécanisme d'ouverture / fermeture du drawer
    /// Le Drawer est implémenté comme DependencyProperty, et est
    /// initialisé par le composant parent.
    /// </summary>
    /// <typeparam name="TViewModel"></typeparam>
    public class ViewWithEditDrawerHandler<TViewModel> : ReactiveUserControl<TViewModel> where TViewModel : class
    {
        public static readonly DependencyProperty EditDrawerHandlerProperty =
            DependencyProperty.Register("EditDrawerHandler", typeof(EditDrawerHandler), typeof(ViewWithEditDrawerHandler<TViewModel>), new FrameworkPropertyMetadata(null));

        public EditDrawerHandler EditDrawerHandler
        {
            get => (EditDrawerHandler)GetValue(EditDrawerHandlerProperty);
            set => SetValue(EditDrawerHandlerProperty, value);
        }

    }
}