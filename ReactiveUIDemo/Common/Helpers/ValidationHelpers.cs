using System.ComponentModel;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ReactiveUI;
using Expression = System.Linq.Expressions.Expression;

namespace ReactiveUIDemo.Common.Helpers
{
    public static class ValidationHelpers
    {
        #region Validation class helpers

        #region Reflected MethodInfos for Validation class

        private static readonly MethodInfo AddValidationErrorMethod = typeof(Validation).GetMethod("AddValidationError", BindingFlags.NonPublic | BindingFlags.Static);

        private static readonly MethodInfo RemoveValidationErrorMethod = typeof(Validation).GetMethod("RemoveValidationError", BindingFlags.NonPublic | BindingFlags.Static);

        #endregion Reflected MethodInfos for Validation class

        /// <summary>
        /// Add a <see cref="ValidationError"/> to the target <see cref="DependencyObject"/>
        /// </summary>
        /// <param name="validationError">The <see cref="ValidationError"/> to add</param>
        /// <param name="targetElement">The <see cref="DependencyObject"/> targeted by the <see cref="ValidationError"/> to add</param>
        internal static void AddValidationError(ValidationError validationError, DependencyObject targetElement)
        {
            AddValidationErrorMethod.Invoke(null, new object[] { validationError, targetElement, true });
        }

        /// <summary>
        /// Remove a <see cref="ValidationError"/> from the target <see cref="DependencyObject"/>
        /// </summary>
        /// <param name="validationError">The <see cref="ValidationError"/> to remove</param>
        /// <param name="targetElement">The <see cref="DependencyObject"/> targeted by the <see cref="ValidationError"/> to remove</param>
        internal static void RemoveValidationError(ValidationError validationError, DependencyObject targetElement)
        {
            RemoveValidationErrorMethod.Invoke(null, new object[] { validationError, targetElement, true });
        }


        /// <summary>
        /// Create and add a <see cref="ValidationError"/> to the target <see cref="DependencyObject"/>
        /// </summary>
        /// <param name="propertyPath">The property path used as key for the <see cref="ValidationError"/> to add</param>
        /// <param name="errorContent">The content of the <see cref="ValidationError"/> to add</param>
        /// <param name="targetElement">The <see cref="DependencyObject"/> targeted by the <see cref="ValidationError"/> to add</param>
        internal static void AddValidationErrorContent(string propertyPath, object errorContent, DependencyObject targetElement)
        {
            // Taking advantage of the BindingInError stored as object to set the property path used to identify the ValidationError
            AddValidationError(new ValidationError(new NotifyDataErrorValidationRule(), propertyPath, errorContent, null), targetElement);
        }

        /// <summary>
        /// Remove any <see cref="ValidationError"/> from the target <see cref="DependencyObject"/> for a given property path
        /// </summary>
        /// <param name="propertyPath">The property path used as key for the <see cref="ValidationError"/> to remove</param>
        /// <param name="targetElement">The <see cref="DependencyObject"/> targeted by the <see cref="ValidationError"/> to remove</param>
        internal static void RemoveValidationErrors(string propertyPath, DependencyObject targetElement)
        {
            // The property path was set in the BindingInError property when adding the ValidationError
            foreach (var validationError in Validation.GetErrors(targetElement).Where(validationError => validationError.BindingInError as string == propertyPath).ToArray())
                RemoveValidationError(validationError, targetElement);
        }

        /// <summary>
        /// Clear all ValidationErrors set on the target <see cref="DependencyObject"/>
        /// </summary>
        /// <param name="targetElement">The <see cref="DependencyObject"/> to clear</param>
        internal static void ClearValidationErrors(DependencyObject targetElement)
        {
            foreach (var validationError in Validation.GetErrors(targetElement).ToArray())
                RemoveValidationErrorMethod.Invoke(null, new object[] { validationError, targetElement, true });
        }

        #endregion Validation class helpers

        #region Private helper extension methods

        /// <summary>
        /// Returns a property path expression as a string.
        /// </summary>
        /// <param name="expression">The property path expression.</param>
        /// <returns>The property path string representing the expression.</returns>
        private static string GetPropertyPath(this Expression expression)
        {
            if (expression is not MemberExpression)
                throw new ArgumentException($"The expression {expression} must be a MemberExpression", nameof(expression));
            
            var path = new StringBuilder();

            // Rewind the hierarchy of MemberExpressions to accumulate the property path of the main Expression
            while (expression is MemberExpression memberExpression)
            {
                if (path.Length > 0)
                    path.Insert(0, '.');
                path.Insert(0, memberExpression.Member.Name);

                expression = memberExpression.Expression ?? throw new ArgumentException($"Unable to obtain parent expression of {memberExpression.Member.Name}", nameof(expression));
            }

            return path.ToString();
        }

        #endregion Private helper extension methods

        #region The ValidationHelpers extension methods

        /// <summary>
        /// Bind a <see cref="ValidationError"/> to a <see cref="DependencyObject"/>.
        /// The <see cref="ValidationError"/> is based on a property validated by an object implementing <see cref="INotifyDataErrorInfo"/>
        /// </summary>
        /// <typeparam name="TView">The view</typeparam>
        /// <typeparam name="TViewModel">The viewModel</typeparam>
        /// <typeparam name="TValidatableObject">The <see cref="INotifyDataErrorInfo"/> object used to listen to validation events</typeparam>
        /// <typeparam name="TProperty">The property on which the validation is done</typeparam>
        /// <param name="view">The view on which the ValidationError is bound to</param>
        /// <param name="viewModel">ViewModel instance. Can be null, used for generic type resolution.</param>
        /// <param name="objectToValidateExpression">The validated object</param>
        /// <param name="propertyToValidateExpression">The validated property, can be a sub property</param>
        /// <param name="targetElementResolver">The targeted <see cref="DependencyObject"/> on which the <see cref="ValidationError"/> is to be bound</param>
        /// <returns>Returns a <see cref="IDisposable"/> object.</returns>
        public static IDisposable BindValidationError<TView, TViewModel, TValidatableObject, TProperty>(this TView view,
            TViewModel viewModel,
            Expression<Func<TViewModel, TValidatableObject>> objectToValidateExpression,
            Expression<Func<TValidatableObject, TProperty>> propertyToValidateExpression,
            Func<TView, DependencyObject> targetElementResolver)
            where TViewModel : class
            where TView : IViewFor<TViewModel>
            where TValidatableObject : INotifyDataErrorInfo
        {
            if (objectToValidateExpression == null) throw new ArgumentNullException(nameof(objectToValidateExpression));
            if (propertyToValidateExpression == null) throw new ArgumentNullException(nameof(propertyToValidateExpression));
            if (targetElementResolver == null) throw new ArgumentNullException(nameof(targetElementResolver));

            var propertyPathToValidate = propertyToValidateExpression.Body.GetPropertyPath();
            var targetElement = targetElementResolver(view);

            return view.ViewModel
                .WhenAnyValue(objectToValidateExpression)
                .StartWith(objectToValidateExpression.Compile().Invoke(view.ViewModel))
                .Do(objectToValidate =>
                {
                    // Clear all validation errors set on the target element for the validated property when the object to validate is set to null
                    if (objectToValidate == null)
                        RemoveValidationErrors(propertyPathToValidate, targetElement);
                })
                .Select(objectToValidate => objectToValidate != null
                    ? Observable.FromEventPattern<DataErrorsChangedEventArgs>(objectToValidate, nameof(objectToValidate.ErrorsChanged))
                    : Observable.Empty<EventPattern<DataErrorsChangedEventArgs>>())
                .Switch() // Subscribe to the latest EventPattern Observable for the object to validate
                .Where(ep => ep.EventArgs.PropertyName == propertyPathToValidate)
                .Select(ep => (INotifyDataErrorInfo)ep.Sender)
                .Subscribe(objectToValidate =>
                {
                    // Remove previous ValidationErrors for this property and add the new ValidationErrors
                    RemoveValidationErrors(propertyPathToValidate, targetElement);
                    foreach (object error in objectToValidate.GetErrors(propertyPathToValidate))
                        AddValidationErrorContent(propertyPathToValidate, error, targetElement);
                });
        }

        #endregion The ValidationHelpers extension methods
    }
}
