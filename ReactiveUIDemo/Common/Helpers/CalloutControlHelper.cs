using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using PlacementMode = System.Windows.Controls.Primitives.PlacementMode;

namespace ReactiveUIDemo.Common.Helpers
{
    /// <summary>
    /// Helper pour la création et l'affichage d'une infobulle
    /// see : https://docs.telerik.com/devtools/wpf/controls/radcallout/overview
    /// </summary>
    public class CalloutControlHelper
    {
        public CalloutControlHelper()
        {
        }

        private RadCallout createCallout()
            => new RadCallout()
            {
                // Rose Caudalie
                Foreground = new SolidColorBrush(Colors.White),
                TextAlignment = TextAlignment.Left,
                Padding = new Thickness(0),
                StrokeThickness = 1,
                UseLayoutRounding = true,
            };


        public RadCallout Show(DataTemplate template, FrameworkElement placementControl, object content = null, double? maxWidth = null,
            double? maxHeight = null, PlacementMode? placementMode = null, SolidColorBrush backgroundColor = null, bool autoClose = true)
        {
            if (template is null) throw new ArgumentNullException(nameof(template));
            if (placementControl is null) throw new ArgumentNullException(nameof(placementControl));
            var callout = createCallout();
            callout.Content = content;
            callout.ContentTemplate = template;
            callout.MaxWidth = maxWidth.GetValueOrDefault(double.PositiveInfinity);
            callout.MaxHeight = maxHeight.GetValueOrDefault(double.PositiveInfinity);
            callout.Background = backgroundColor ?? new SolidColorBrush((Color) ColorConverter.ConvertFromString("#FF006BDC"));
            callout.TextWrapping = TextWrapping.Wrap;
            callout.CalloutType = CalloutType.RoundedRectangle;

            CalloutPopupService.Show(callout, placementControl,
                new CalloutPopupSettings()
                {
                    AutoClose = autoClose,
                    ShowAnimationDuration = 0.2,
                    CloseAnimationDuration = 0.2,
                    Placement = placementMode ?? PlacementMode.Absolute
                });
            return callout;
        }
        public RadCallout ShowError(DataTemplate template, FrameworkElement placementControl, object content = null, double? maxWidth = null,
            double? maxHeight = null, PlacementMode? placementMode = null, bool autoClose = true)
            => this.Show(template, placementControl, content, maxWidth, maxHeight, placementMode,
                backgroundColor: Application.Current.Resources["ErrorColor"] as SolidColorBrush,
                autoClose);
        public void Close(RadCallout callout) => CalloutPopupService.Close(callout);
        public void CloseAll() => CalloutPopupService.CloseAll();
    }
}