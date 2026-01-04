using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Narandza___matrica
{
    public class HealthyToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isHealthy = value is bool b && b;
            return isHealthy ? Brushes.Orange : Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
