using System.Globalization;
using System.Windows.Data;

namespace Inventory.Model.Utils
{
    public class RadioBoolToIntConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int integer = (int)value;

            if (int.TryParse(parameter.ToString(), out int paramInteger) && integer == paramInteger)
                return true;
            else
                return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return parameter;
        }
    }
}