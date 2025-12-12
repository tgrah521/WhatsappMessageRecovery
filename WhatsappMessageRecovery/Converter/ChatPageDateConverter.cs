using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappMessageRecovery.Converter
{
    internal class ChatPageDateConverter: IValueConverter
    {
        public void Convert() { }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is DateTime dateTime)
            {
                var diff = DateTime.Now - dateTime;
                if (diff.TotalHours < 24)
                {
                    return dateTime.ToString("HH:mm");
                }
                else
                {
                    return dateTime.ToString("dd.MM.yy");
                }
            }
            return value;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
