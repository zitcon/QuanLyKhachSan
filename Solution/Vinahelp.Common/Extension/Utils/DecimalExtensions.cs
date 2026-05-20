using System;
using System.Collections.Generic;
using System.Globalization;

namespace Vinahelp.Common.Extension.Utils
{
    public static class DecimalExtensions
    {
        public static string ToVnCurrencyString(this decimal current)
        {
            CultureInfo usCulture = CultureInfo.CreateSpecificCulture("vi-VN");
            NumberFormatInfo vnFormatNumber = (NumberFormatInfo)usCulture.NumberFormat.Clone();
            vnFormatNumber.CurrencyGroupSeparator = ".";
            vnFormatNumber.CurrencyDecimalSeparator = ",";
            vnFormatNumber.CurrencyDecimalDigits = 0;
            return current.ToString("C", vnFormatNumber);
        }

        public static string ToVnNumberString(this decimal? number)
        {
            string str = string.Empty;
            if (number.HasValue)
            {
                CultureInfo usCulture = CultureInfo.CreateSpecificCulture("vi-VN");
                NumberFormatInfo vnFormatNumber = (NumberFormatInfo)usCulture.NumberFormat.Clone();
                vnFormatNumber.NumberGroupSeparator = ".";
                vnFormatNumber.NumberDecimalSeparator = ",";
                vnFormatNumber.NumberDecimalDigits = 0;
                str = number.Value.ToString("n", vnFormatNumber);
            }
            return str;
        }

        public static string ToVnNumberString(this decimal number)
        {
            CultureInfo usCulture = CultureInfo.CreateSpecificCulture("vi-VN");
            NumberFormatInfo vnFormatNumber = (NumberFormatInfo)usCulture.NumberFormat.Clone();
            vnFormatNumber.NumberGroupSeparator = ".";
            vnFormatNumber.NumberDecimalSeparator = ",";
            vnFormatNumber.NumberDecimalDigits = 0;
            return number.ToString("n", vnFormatNumber);
        }

        public static string ToVnNumberString(this decimal number, int digists)
        {
            CultureInfo usCulture = CultureInfo.CreateSpecificCulture("vi-VN");
            NumberFormatInfo vnFormatNumber = (NumberFormatInfo)usCulture.NumberFormat.Clone();
            vnFormatNumber.NumberGroupSeparator = ".";
            vnFormatNumber.NumberDecimalSeparator = ",";
            vnFormatNumber.NumberDecimalDigits = digists;
            return number.ToString("n", vnFormatNumber);
        }

        public static string ToVnNumberString(this int number)
        {
            CultureInfo usCulture = CultureInfo.CreateSpecificCulture("vi-VN");
            NumberFormatInfo vnFormatNumber = (NumberFormatInfo)usCulture.NumberFormat.Clone();
            vnFormatNumber.NumberGroupSeparator = ".";
            vnFormatNumber.NumberDecimalSeparator = ",";
            vnFormatNumber.NumberDecimalDigits = 0;
            return number.ToString("n", vnFormatNumber);
        }

        // Chuyển số tiền thành chữ
        public static string ConverNumberToStringVn(this decimal number)
        {
            string str = "";
            decimal term = number;
            // Số tiền hơn 1 tỷ
            if (term > 999999999)
            {
                decimal billion = decimal.Floor(term / 1000000000);
                term %= 1000000000;
                str += ConverSubNumberToString(billion) + "tỷ ";
            }
            // Số tiền hơn 1 triệu
            if (term > 999999)
            {
                decimal billion = decimal.Floor(term / 1000000);
                term %= 1000000;
                str += ConverSubNumberToString(billion) + "triệu ";
            }
            // Số tiền hơn 1 nghìn
            if (term > 999)
            {
                decimal billion = decimal.Floor(term / 1000);
                term %= 1000;
                str += ConverSubNumberToString(billion) + "nghìn ";
            }
            // number lớn hơn bé hơn 1000
            if (term > 0 && term < 999)
            {
                str += ConverSubNumberToString(term);
            }

            return UcFirst(str) + " đồng";
        }

        #region Helper

        private static string ConverSubNumberToString(decimal number)
        {
            var str = "";
            Dictionary<int, string> convert = new Dictionary<int, string>
            {
                { 0, "không" },
                { 1, "một" },
                { 2, "hai" },
                { 3, "ba" },
                { 4, "bốn" },
                { 5, "năm" },
                { 6, "sáu" },
                { 7, "bảy" },
                { 8, "tám" },
                { 9, "chín" },
                { 10, "mười" },
                { 11, "mười một" },
                { 12, "mười hai" },
                { 13, "mười ba" },
                { 14, "mười bốn" },
                { 15, "mười lăm" },
                { 16, "mười sáu" },
                { 17, "mười bảy" },
                { 18, "mười tám" },
                { 19, "mười chín" },
                { 20, "hai mươi" },
            };
            Dictionary<int, string> convert2 = new Dictionary<int, string>
            {
                { 0, "" },
                { 1, "mốt" },
                { 2, "hai" },
                { 3, "ba" },
                { 4, "bốn" },
                { 5, "năm" },
                { 6, "sáu" },
                { 7, "bảy" },
                { 8, "tám" },
                { 9, "chín" },
                { 10, "mười" },
                { 11, "mười một" },
                { 12, "mười hai" },
                { 13, "mười ba" },
                { 14, "mười bốn" },
                { 15, "mười lăm" },
                { 16, "mười sáu" },
                { 17, "mười bảy" },
                { 18, "mười tám" },
                { 19, "mười chín" },
                { 20, "hai mươi" },
            };

            if (number >= 100)
            {
                int subHundred = (int)decimal.Floor(number / 100);
                number %= 100;
                str += convert[subHundred] + " trăm ";
                if (number > 0)
                {
                    if (number > 20)
                    {
                        int subTen = (int)decimal.Floor(number / 10);
                        number %= 10;
                        str += convert[subTen] + " mươi ";
                        if (number > 0)
                        {
                            str += convert2[(int)number] + " ";
                        }
                    }
                    else
                    {
                        if (number > 0 && number < 10)
                        {
                            str += "lẻ " + convert[(int)number] + " ";
                        }
                        else
                        {
                            str += convert[(int)number] + " ";
                        }
                    }
                }
            }
            else if (number > 20)
            {
                int subTen = (int)decimal.Floor(number / 10);
                number %= 10;
                str += convert[subTen] + " mươi ";
                if (number > 0)
                {
                    str += convert2[(int)number] + " ";
                }
            }
            else
            {
                str += convert[(int)number] + " ";
            }
            return str;
        }

        private static string UcFirst(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            return char.ToUpper(str[0]) + str.Substring(1);
        }

        #endregion"


    }
}

