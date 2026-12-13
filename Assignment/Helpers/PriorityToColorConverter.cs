using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Assignment.Helpers
{
    public class PriorityToColorConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value == null)
                return Brushes.White;

            Color color = PriorityColorMapper.GetColor(
                System.Convert.ToInt32(value));

            return new SolidColorBrush(color);
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}