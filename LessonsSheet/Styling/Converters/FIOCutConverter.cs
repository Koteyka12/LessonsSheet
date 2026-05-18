using LessonsSheet.Common.Extensions;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LessonsSheet.Styling.Converters
{
    public class FIOCutConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((string)value).CutFIO();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
