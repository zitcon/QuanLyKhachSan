using System;


namespace Vinahelp.Common.Extension.Utils
{
    public static class DateExtensions
    {
        public static string ToStringDMY(this DateTime date)
        {
            return date.ToString("dd/MM/yyyy");
        }

        public static string ToStringDMY(this DateTime? date)
        {
            string str = string.Empty;
            if (date.HasValue)
            {
                str = date.Value.ToString("dd/MM/yyyy");
            }
            return str;
        }

        public static string ToStringDMY_Hm(this DateTime? date)
        {
            string str = string.Empty;
            if (date.HasValue)
            {
                str = date.Value.ToString("dd/MM/yyy HH:mm");
            }
            return str;
        }

        public static string ToStringHmsDMY(this DateTime? date)
        {
            string str = string.Empty;
            if (date.HasValue)
            {
                str = date.Value.ToString("HH:mm:ss dd/MM/yyy");
            }
            return str;
        }


        public static string ToStringDocumentary(this DateTime date)
        {
            string str;
            str = "Đà Nẵng, ngày " + date.Day;
            if (date.Month > 9)
            {
                str += " tháng " + date.Month;
            }
            else
            {
                str += " tháng 0" + date.Month;
            }
            str += " năm " + date.Year;
            return str;
        }


        public static int GetQuarter(this DateTime date)
        {
            int quarter = date.Month / 3;
            int modQuart = date.Month % 3;
            if (modQuart > 0)
            {
                quarter = quarter + 1;
            }
            return quarter;
        }
    }
}

