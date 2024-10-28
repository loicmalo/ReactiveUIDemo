using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace ReactiveUIDemo.Common.Converters
{
    public enum EDoubleComparison
    {
        Equal,
        NotEqual,
        Greater,
        GreaterOrEqual,
        Less,
        LessOrEqual,
    }

    public class DoubleComparisonConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 2)
                throw new InvalidOperationException($"This MultiValueConverter needs 2 values");

            if (parameter is not string parameterString || !Enum.TryParse<EDoubleComparison>(parameterString, out var comparison))
                throw new InvalidOperationException("This MultiValueConverter needs a EDoubleComparison parameter");

            if (values.OfType<double>().Count() != 2)
                return null;

            double v0 = (double)values[0];
            double v1 = (double)values[1];

            return comparison switch
            {
                EDoubleComparison.Equal => Math.Abs(v0 - v1) <= 10e-6,
                EDoubleComparison.NotEqual => Math.Abs(v0 - v1) > 10e-6,
                EDoubleComparison.Greater => v0 > v1,
                EDoubleComparison.GreaterOrEqual => v0 >= v1,
                EDoubleComparison.Less => v0 < v1,
                EDoubleComparison.LessOrEqual => v0 <= v1,
                _ => throw new ArgumentOutOfRangeException()
            };

        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new InvalidOperationException("This MultiValueConverter cannot convert back");
        }
    }
}
