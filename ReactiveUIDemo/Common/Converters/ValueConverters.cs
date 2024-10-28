using System;
using System.Globalization;
using System.Windows.Data;

// Converters Xaml
// Avant d'en ajouter un, vérifier s'il n'existe chez Telerik :
// https://docs.telerik.com/devtools/wpf/common-information/mvvm-helpers/common-converters
namespace ReactiveUIDemo.Common.Converters
{
    /// <summary>
    /// Inversion booléenne dans du XAML
    /// https://stackoverflow.com/questions/1039636/how-to-bind-inverse-boolean-properties-in-wpf
    /// </summary>
    [ValueConversion(typeof(bool), typeof(bool))]
    public class InverseBooleanConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture)
        {
            if (targetType != typeof(bool))
                throw new InvalidOperationException("The target must be a boolean");

            return !(bool) value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        #endregion
    }

    /// <summary>
    /// Converts null to boolean.
    /// Source : <see cref="http://vladimir-kurka.blogspot.com/2010/07/nulltoboolvalueconverter-for-wpf.html">source</see>
    /// </summary>
    /// <remarks>
    /// If parameter is not specified or specified with null:
    /// if passed value is null then true is returned, otherwise false.
    /// If parameter is specified then inversion is done:
    /// if passed value is null then false is returned, otherwise true.
    /// </remarks>
    [ValueConversion(typeof(object), typeof(bool))]
    public class NullToBoolValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => parameter == null ? value == null : value != null;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value;
    }
    
    public class FileSizeFormatConverter : IValueConverter
    {
        private readonly string[] sizes = { "o", "Ko", "Mo", "Go", "To" };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var number = System.Convert.ToInt64(value);
           
            string[] sizes = { "o", "Ko", "Mo", "Go", "To" };
            int order = number > 0 ? (int) Math.Floor(Math.Log(number, 1024)) : 0;
            double len =  number / Math.Pow(1024, order);
            
            return $"{len:0.##} {sizes[order]}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }    
    
    /// <summary>
    /// Convertit la date 01/01/1900 00:00:00 en chaîne de caractère vide
    /// Dans certaines tables (vu sur F_GLOSSAIRE), cette date est utilisée pour representer une valeur
    /// nulle. 
    /// </summary>
    public class CaudalieMinDateToEmptyStringConverter : IValueConverter
    {
        private readonly DateTime _minDate = new DateTime( 1900, 1, 1, 0, 0, 0, DateTimeKind.Utc );
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is DateTime time && time == _minDate)
            {
                 return string.Empty;
            } else
                return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }        
}