using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NET_Final_Project.Helpers
{
    public class CaToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || value.ToString() == "-")
                return new SolidColorBrush(Color.FromRgb(189, 195, 199)); // Xám nhạt

            return new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Xanh lá
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}