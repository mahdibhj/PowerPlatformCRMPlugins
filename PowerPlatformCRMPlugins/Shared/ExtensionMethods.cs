using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerPlatform.Plugins
{
    public static class ExtensionMethods
    {
        public static string ExtractYearDateTime(this DateTime createdOn)
        {
            var dateTime = DateTime.Parse(createdOn.ToString(), null, DateTimeStyles.AssumeUniversal);// Parse the string to a DateTime object with DateTimeStyles

            int year = dateTime.Year;// Extract the year

            return year.ToString();
        }
    }
}
