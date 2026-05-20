using System;


namespace Vinahelp.Common.Blazor.Client.Core.Utils.Extensions
{
    public static class DateExtensions
    {
        public static string ToStringDMY_Hm(this DateTime? date)
        {
            string str = String.Empty;
            if(date.HasValue)
            {
                str = date.Value.ToString("dd/MM/yyy HH:mm");
            }
            return str;
        }
    }
}

