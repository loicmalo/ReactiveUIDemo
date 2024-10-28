using System;
using System.Reactive.Disposables;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using ReactiveUI;
using ReactiveUIDemo.Common.Helpers;
using Splat;

namespace ReactiveUIDemo.Common.Abstractions
{
    /// <summary>
    /// Implémente le mécanisme d'ouverture/fermeture du drawer d'édition
    /// </summary>
    /// <typeparam name="TViewModel"></typeparam>
    public class ViewWithEditDrawer<TViewModel> : ReactiveUserControl<TViewModel>, IEnableLogger where TViewModel : class
    {
        private DoubleAnimation _showAnimation;
        private DoubleAnimation _hideAnimation;
        private DoubleAnimation _increaseOpacityAnimation;
        private DoubleAnimation _decreaseOpacityAnimation;

        public static readonly DependencyProperty EditDrawerHandlerProperty =
            DependencyProperty.Register("EditDrawerHandler", typeof(EditDrawerHandler), typeof(ViewWithEditDrawer<TViewModel>), new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Ce handler possède les ReactiveCommands d'ouverture et de fermeture
        /// Il est partagé avec les contrôles enfants, qui peuvent déclencher
        /// son ouverture ou sa fermeture 
        /// </summary>
        public EditDrawerHandler EditDrawerHandler
        {
            get => (EditDrawerHandler)GetValue(EditDrawerHandlerProperty);
            set => SetValue(EditDrawerHandlerProperty, value);
        }

        private Grid Overlay { get; set; }

        private Grid EditPlaceHolder { get; set; }
        
        protected void InitDrawer(Grid overlay, Grid editPlaceHolder)
        {
            EditDrawerHandler = new EditDrawerHandler();
            this.Overlay = overlay;
            this.EditPlaceHolder = editPlaceHolder;

            _showAnimation = new DoubleAnimation()
            {
                From = 0,
                To = 230,
                Duration = new Duration(TimeSpan.FromMilliseconds(350))
            };

            _hideAnimation = new DoubleAnimation()
            {
                From = 230,
                To = 0,
                Duration = new Duration(TimeSpan.FromMilliseconds(350))
            };

            _increaseOpacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1.0,
                Duration = new Duration(TimeSpan.FromMilliseconds(350))
            };

            _decreaseOpacityAnimation = new DoubleAnimation
            {
                From = 1.0,
                To = 0,
                Duration = new Duration(TimeSpan.FromMilliseconds(350))
            };
            _decreaseOpacityAnimation.Completed += ( sender,  args) => Overlay.Visibility = Visibility.Hidden;

            this.WhenActivated(disposables =>
            {
                // DRAWER D'EDITION
                // Affiche le drawer quand un user control d'édition a été spécifié
                EditDrawerHandler.OpenEditDrawerCommand
                    .Subscribe(ShowEditForm)
                    .DisposeWith(disposables);

                // DRAWER D'EDITION
                EditDrawerHandler.CloseEditDrawerCommand
                    .Subscribe(_ => HideEditForm())
                    .DisposeWith(disposables);
            });
        }

        /// <summary>
        /// Affiche le drawer d'édition et y ajoute
        /// le user control spécifié en paramètre
        /// </summary>
        /// <param name="userControl"></param>
        private void ShowEditForm(UserControl userControl)
        {
            if (EditPlaceHolder.Children.Count > 0)
                EditPlaceHolder.Children.Remove(EditPlaceHolder.Children[0]);

            Overlay.Visibility = Visibility.Visible;
            Overlay.BeginAnimation(OpacityProperty, _increaseOpacityAnimation);

            if (userControl.Width > 0)
                _showAnimation.To = userControl.Width;
            EditPlaceHolder.BeginAnimation(WidthProperty, _showAnimation);
            EditPlaceHolder.Children.Clear();
            EditPlaceHolder.Children.Add(userControl);
        }

        /// <summary>
        /// Cache le drawer d'édition
        /// </summary>
        private void HideEditForm()
        {
            Overlay.BeginAnimation(OpacityProperty, _decreaseOpacityAnimation);
            _hideAnimation.From = EditPlaceHolder.ActualWidth;
            EditPlaceHolder.BeginAnimation(WidthProperty, _hideAnimation);
        }
    }
}