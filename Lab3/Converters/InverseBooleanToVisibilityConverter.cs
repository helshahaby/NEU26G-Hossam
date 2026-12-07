
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace QuizConfigurator.Converters
{
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            bool isVisible = value is bool booleanValue && !booleanValue;

            return isVisible
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            return value is Visibility visibility &&
                   visibility != Visibility.Visible;
        }
    }
}
