using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AgroLinkIA.PRE.Servicios
{
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
                              object parameter, CultureInfo culture)
            => string.IsNullOrEmpty(value?.ToString())
               ? Visibility.Collapsed
               : Visibility.Visible;

        public object ConvertBack(object value, Type targetType,
                                  object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}