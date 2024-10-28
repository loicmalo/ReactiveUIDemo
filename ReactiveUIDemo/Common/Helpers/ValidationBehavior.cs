using System.Windows;
using System.Windows.Controls;

namespace ReactiveUIDemo.Common.Helpers
{
    public class ValidationBehaviors : DependencyObject
    {
        #region ReportChildrenValidationErrors attached property

        public bool ReportChildrenValidationErrors
        {
            get => (bool)GetValue(ReportChildrenValidationErrorsProperty);
            set => SetValue(ReportChildrenValidationErrorsProperty, value);
        }

        // Using a DependencyProperty as the backing store for ReportChildrenValidationErrors.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ReportChildrenValidationErrorsProperty =
            DependencyProperty.RegisterAttached("ReportChildrenValidationErrors", typeof(bool), typeof(ValidationBehaviors), new PropertyMetadata(false, OnReportChildrenValidationErrorsChanged));

        #endregion ReportChildrenValidationErrors attached property

        private static void OnReportChildrenValidationErrorsChanged(DependencyObject attachedDependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var mustReport = (e.NewValue as bool?).GetValueOrDefault();
            var wasReporting = (e.OldValue as bool?).GetValueOrDefault();

            if (mustReport && !wasReporting)
            {
                Validation.AddErrorHandler(attachedDependencyObject, OnChildrenValidationError);
            }
            else if (!mustReport && wasReporting)
            {
                Validation.RemoveErrorHandler(attachedDependencyObject, OnChildrenValidationError);
            }
        }

        private static void OnChildrenValidationError(object sender, ValidationErrorEventArgs e)
        {
            if (sender is not DependencyObject attachedDependencyObject) throw new InvalidOperationException();

            var errors = Validation.GetErrors(attachedDependencyObject);
            switch (e.Action)
            {
                case ValidationErrorEventAction.Added:
                    if (!errors.Contains(e.Error))// avoiding rentry when adding the child's validationError
                        ValidationHelpers.AddValidationError(e.Error, attachedDependencyObject);
                    break;
                case ValidationErrorEventAction.Removed:
                    if (errors.Contains(e.Error))// avoiding rentry when removing the child's validationError
                        ValidationHelpers.RemoveValidationError(e.Error, attachedDependencyObject);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}