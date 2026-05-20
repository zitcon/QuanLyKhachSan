#region Copyright Vinahelp 2010-2025
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
// ===================================================================================
// Tất cả các quyền được bảo lưu. Cấm sao chép toàn bộ hoặc một phần bằng phương tiện
// điện tử, cơ khí hoặc bất kỳ hình thức sao chép nào khác mà chưa có sự chấp nhận
// của chủ sở hữu quyền tác giả.
//
#endregion


using Newtonsoft.Json;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Vinahelp.Common.Extension.Utils
{
    public static class StringExtension
    {

        public static string ToBase64(this object obj)
        {
            string json = JsonConvert.SerializeObject(obj);

            byte[] bytes = Encoding.Default.GetBytes(json);

            return Convert.ToBase64String(bytes);
        }

        public static T FromBase64<T>(this string base64Text)
        {
            byte[] bytes = Convert.FromBase64String(base64Text);

            string json = Encoding.Default.GetString(bytes);

            return JsonConvert.DeserializeObject<T>(json);
        }


        public static string ConvertToStandardText(this string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return content;
            }

            string text = HttpUtility.HtmlDecode(content);
            text = text.Replace(Convert.ToChar(0X00A0).ToString(), " "); // Non-breaking space in MAC            
            text = text.RemoveControlCharacters();
            text = text.ConvertToUnicodeDungSan();
            text = text.Trim();
            return text;
        }


        /// <summary>
        /// Chuyển tiếng việt từ Unicode tổ hợp thành Unicode dựng sẵn
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static string ConvertToUnicodeDungSan(this string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return content;
            }

            content = content.Replace("á", "á");
            content = content.Replace("à", "à");
            content = content.Replace("ả", "ả");
            content = content.Replace("ã", "ã");
            content = content.Replace("ạ", "ạ");

            content = content.Replace("ấ", "ấ");
            content = content.Replace("ầ", "ầ");
            content = content.Replace("ẩ", "ẩ");
            content = content.Replace("ẫ", "ẫ");
            content = content.Replace("ậ", "ậ");

            content = content.Replace("ắ", "ắ");
            content = content.Replace("ằ", "ằ");
            content = content.Replace("ẳ", "ẳ");
            content = content.Replace("ẵ", "ẵ");
            content = content.Replace("ặ", "ặ");

            content = content.Replace("é", "é");
            content = content.Replace("è", "è");
            content = content.Replace("ẻ", "ẻ");
            content = content.Replace("ẽ", "ẽ");
            content = content.Replace("ẹ", "ẹ");

            content = content.Replace("ế", "ế");
            content = content.Replace("ề", "ề");
            content = content.Replace("ể", "ể");
            content = content.Replace("ễ", "ễ");
            content = content.Replace("ệ", "ệ");

            content = content.Replace("í", "í");
            content = content.Replace("ì", "ì");
            content = content.Replace("ỉ", "ỉ");
            content = content.Replace("ĩ", "ĩ");
            content = content.Replace("ị", "ị");

            content = content.Replace("ý", "ý");
            content = content.Replace("ỳ", "ỳ");
            content = content.Replace("ỷ", "ỷ");
            content = content.Replace("ỹ", "ỹ");
            content = content.Replace("ỵ", "ỵ");

            content = content.Replace("ó", "ó");
            content = content.Replace("ò", "ò");
            content = content.Replace("ỏ", "ỏ");
            content = content.Replace("õ", "õ");
            content = content.Replace("ọ", "ọ");

            content = content.Replace("ố", "ố");
            content = content.Replace("ồ", "ồ");
            content = content.Replace("ổ", "ổ");
            content = content.Replace("ỗ", "ỗ");
            content = content.Replace("ộ", "ộ");

            content = content.Replace("ớ", "ớ");
            content = content.Replace("ờ", "ờ");
            content = content.Replace("ở", "ở");
            content = content.Replace("ỡ", "ỡ");
            content = content.Replace("ợ", "ợ");

            content = content.Replace("ú", "ú");
            content = content.Replace("ù", "ù");
            content = content.Replace("ủ", "ủ");
            content = content.Replace("ũ", "ũ");
            content = content.Replace("ụ", "ụ");

            content = content.Replace("ứ", "ứ");
            content = content.Replace("ừ", "ừ");
            content = content.Replace("ử", "ử");
            content = content.Replace("ữ", "ữ");
            content = content.Replace("ự", "ự");

            return content;
        }

        public static string RemoveControlCharacters(this string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return content;
            }

            //Lấy danh sách các ký tự điều khiển
            List<char> controlChars = new List<char>();
            for (int ctr = 0x00; ctr <= 0xFFFF; ctr++)
            {
                char ch = Convert.ToChar(ctr);
                if (char.IsControl(ch))
                {
                    controlChars.Add(ch);
                }
            }

            //Thay thế
            foreach (char ch in controlChars)
            {
                content = content.Replace(ch.ToString(), " ");
            }
            return content;
        }


        public static void SplitIntoTwo(this string original, ref string destination, int stringLength1, ref string destinationOverflow, int stringLength1Overflow)
        {
            if (string.IsNullOrEmpty(original))
            {
                return;
            }

            if (original.Length > stringLength1)
            {
                destination = original.Substring(0, stringLength1);
                int num = original.Length - stringLength1;
                if (num > stringLength1Overflow)
                {
                    num = stringLength1Overflow;
                }

                destinationOverflow = original.Substring(stringLength1, num);
            }
            else
            {
                destination = original;
            }
        }

        public static bool IsNumeric(this string val, NumberStyles NumberStyle, string CultureName)
        {
            double result;
            return double.TryParse(val, NumberStyle, new CultureInfo(CultureName), out result);
        }

        public static bool IsNumeric(this string val, NumberStyles NumberStyle)
        {
            double result;
            return double.TryParse(val, NumberStyle, CultureInfo.CurrentCulture, out result);
        }

        public static string RemoveSpecialCharacters(this string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                char[] anyOf = new char[12]
                {
                    '=', '\\', ';', '.', ':', ',', '+', '*', '-', '(',
                    ')', ' '
                };
                value = value.Trim();
                int startIndex;
                while ((startIndex = value.IndexOfAny(anyOf)) >= 0)
                {
                    value = value.Remove(startIndex, 1);
                }
            }

            return value;
        }

        public static void ParseFullName(this string fullName, out string firstName, out string middleInitial, out string lastName)
        {
            firstName = string.Empty;
            middleInitial = string.Empty;
            lastName = string.Empty;
            bool flag = true;
            while (flag)
            {
                fullName = fullName.Replace("  ", " ");
                flag = fullName.Contains("  ");
            }

            string[] separator = new string[1] { " " };
            string[] array = fullName.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            if (array.Count() == 1)
            {
                firstName = array[0];
            }
            else if (array.Count() == 2)
            {
                firstName = array[0];
                lastName = array[1];
            }
            else if (array.Count() >= 3)
            {
                firstName = array[0];
                middleInitial = array[1];
                lastName = string.Join(" ", array.Skip(2).ToArray());
            }
        }

        public static void ParseFullName(this string fullName, out string firstName, out string lastName)
        {
            firstName = string.Empty;
            lastName = string.Empty;
            string[] separator = new string[1] { " " };
            string[] array = fullName.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            int num = array.Count();
            if (num == 1)
            {
                lastName = array[0];
            }

            if (num > 1)
            {
                lastName = array[num - 1];
                List<string> list = new List<string>();
                for (int i = 0; i < num - 1; i++)
                {
                    list.Add(array[i]);
                }

                firstName = string.Join(" ", list.ToArray());
            }
        }

        public static List<string> Wrap(this string text, int margin)
        {
            int num = 0;
            List<string> list = new List<string>();
            text = Regex.Replace(text, "\\s", " ").Trim();
            int num2;
            while ((num2 = num + margin) < text.Length)
            {
                while (text[num2] != ' ' && num2 > num)
                {
                    num2--;
                }

                if (num2 == num)
                {
                    num2 = num + margin;
                }

                list.Add(text.Substring(num, num2 - num));
                num = num2 + 1;
            }

            if (num < text.Length)
            {
                list.Add(text.Substring(num));
            }

            return list;
        }

        public static string StripTagsRegex(this string source)
        {
            return Regex.Replace(source, "<.*?>", " ");
        }

        public static string ReplaceHtmlBreaks(this string source)
        {
            if (string.IsNullOrEmpty(source))
                return source;

            // Thay thế cả "</br>" và "<br>"
            string result = source
                .Replace("</br>", "\n")
                .Replace("<br>", "\n");

            return result;
        }

        public static string ReplaceHtmlParagraph(this string source)
        {
            // Using regex to replace <p>content</p> with content\n\n
            string pattern = @"<p>(.*?)</p>";
            string replacement = "$1\n\n";

            return Regex.Replace(source, pattern, replacement);
        }

        public static string StripTagsRegexCompiled(this string source)
        {
            Regex regex = new Regex("<.*?>", RegexOptions.Compiled);
            return regex.Replace(source, string.Empty);
        }

        public static string StripTagsCharArray(this string source)
        {
            char[] array = new char[source.Length];
            int num = 0;
            bool flag = false;
            foreach (char c in source)
            {
                switch (c)
                {
                    case '<':
                        flag = true;
                        continue;
                    case '>':
                        flag = false;
                        continue;
                }

                if (!flag)
                {
                    array[num] = c;
                    num++;
                }
            }

            return new string(array, 0, num);
        }

        public static string FixedLengthString(this string text, int length)
        {
            string[] separator = new string[1] { " " };
            string[] source = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            int num = source.Count();
            if (num > length)
            {
                source = source.Take(length).ToArray();
                text = string.Join(" ", source) + "...";
            }

            return text;
        }

        public static string ReplaceDiacritics(this string source)
        {
            string text = source.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder();
            string text2 = text;
            foreach (char c in text2)
            {
                UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            string text3 = stringBuilder.ToString().Normalize(NormalizationForm.FormC);
            text3 = text3.Replace('đ', 'd');
            return text3.Replace('Đ', 'D');
        }

        public static string ToCamelCase(this string input)
        {
            if (input == null)
            {
                return "";
            }

            TextInfo textInfo = new CultureInfo("en-US", useUserOverride: false).TextInfo;
            return textInfo.ToTitleCase(input.Trim());
        }

        public static string GenerateFileNameFromString(this string source)
        {
            string input = source.ReplaceDiacritics();
            input = input.ToCamelCase();
            while (input.Contains("  "))
            {
                input = input.Replace("  ", " ");
            }

            input = input.Replace(' ', '-');
            return Regex.Replace(input, "[^a-zA-Z0-9\\-_.]+", "", RegexOptions.Compiled);
        }

        public static string GenerateFileNameFromString(this string source, int lenght)
        {
            string text = source.GenerateFileNameFromString();
            if (lenght <= 0 || text.Length <= lenght)
            {
                return text;
            }

            return text.Substring(0, lenght);
        }

        public static int CountWords(this string source)
        {
            if (source.Length == 0)
            {
                return 0;
            }

            source = source.StripTagsRegex();
            source = source.Trim();
            bool flag = true;
            while (flag)
            {
                source = source.Replace("  ", " ");
                flag = source.Contains("  ");
            }

            string[] separator = new string[7] { " ", "\t", "\r", "\n", "\u00a0", "\u00a0", "\u00a0" };
            string[] array = source.Split(separator, StringSplitOptions.RemoveEmptyEntries);
            return array.Length;
        }

        public static string GenerateToKey(this string source)
        {
            string input = source.ReplaceDiacritics();
            input = input.ToCamelCase();
            while (input.Contains("  "))
            {
                input = input.Replace("  ", " ");
            }

            input = input.Replace(' ', '-');
            while (input.Contains("--"))
            {
                input = input.Replace("--", "-");
            }

            input = input.Replace(".", "");
            return Regex.Replace(input, "[^a-zA-Z0-9\\-_.]+", "", RegexOptions.Compiled);
        }

        public static string RemoveFirstString(this string source, string firstString)
        {
            string text = source.Substring(0, firstString.Length);
            if (text == firstString)
            {
                return source.Substring(firstString.Length, source.Length - firstString.Length);
            }

            return source;
        }

        public static string ReplaceToStandardQuote(this string content)
        {
            Regex regex = new Regex("\"[^\\s\\t\\n]", RegexOptions.IgnoreCase);
            Match match = regex.Match(content);
            while (match.Success)
            {
                string text = match.ToString();
                string newValue = text.Replace("\"", "“");
                content = content.Replace(text, newValue);
                match = match.NextMatch();
            }

            Regex regex2 = new Regex("[^\\s\\t\\n]\"", RegexOptions.IgnoreCase);
            Match match2 = regex2.Match(content);
            while (match2.Success)
            {
                string text2 = match2.ToString();
                string newValue2 = text2.Replace("\"", "”");
                content = content.Replace(text2, newValue2);
                match2 = match2.NextMatch();
            }

            Regex regex3 = new Regex("[\\s\\t\\n]\"[\\s\\t\\n]", RegexOptions.IgnoreCase);
            Match match3 = regex3.Match(content);
            while (match3.Success)
            {
                string text3 = match3.ToString();
                string newValue3 = text3.Replace("\"", "”");
                content = content.Replace(text3, newValue3);
                match3 = match3.NextMatch();
            }

            return content;
        }

        public static string RemoveHtmlStyle(this string content)
        {
            Regex regex = new Regex("<\\w+ [^>]*?>", RegexOptions.IgnoreCase);
            Match match = regex.Match(content);
            while (match.Success)
            {
                string text = match.ToString();
                Regex regex2 = new Regex("style=['\"].*?['\"]");
                string newValue = regex2.Replace(text, "");
                content = content.Replace(text, newValue);
                match = match.NextMatch();
            }

            return content;
        }

        public static string RemoveHtmlFontSize(this string content)
        {
            Regex regex = new Regex("<\\w+ (?:.|\\n)*?(font-size:)(?:.|\\n)*?[^>]*?>", RegexOptions.IgnoreCase);
            Match match = regex.Match(content);
            while (match.Success)
            {
                string text = match.ToString();
                Regex regex2 = new Regex("font-size: (\\d|\\.)+(px|rem)(;)?");
                string newValue = regex2.Replace(text, "");
                content = content.Replace(text, newValue);
                match = match.NextMatch();
            }

            return content;
        }

        public static string RemoveHtmlStyleInSpan(this string content)
        {
            Regex regex = new Regex("<span[^>]*?>", RegexOptions.IgnoreCase);
            Match match = regex.Match(content);
            while (match.Success)
            {
                string text = match.ToString();
                Regex regex2 = new Regex("style=['\"].*?['\"]");
                string newValue = regex2.Replace(text, "");
                content = content.Replace(text, newValue);
                match = match.NextMatch();
            }

            return content;
        }

        public static string RemoveHtmlStyleInP(this string content)
        {
            Regex regex = new Regex("<p[^>]*?>", RegexOptions.IgnoreCase);
            Match match = regex.Match(content);
            while (match.Success)
            {
                string text = match.ToString();
                Regex regex2 = new Regex("style=['\"].*?['\"]");
                string newValue = regex2.Replace(text, "");
                content = content.Replace(text, newValue);
                match = match.NextMatch();
            }

            return content;
        }

        public static string RemoveHtmlAtributeInP(this string content)
        {
            Regex regex = new Regex("<p [^>]*?>", RegexOptions.IgnoreCase);
            content = regex.Replace(content, "<p>");
            return content;
        }

        public static string RemoveCharactersHtmlOrJavascript(this string content)
        {
            string pattern = "[^a-zA-Z0-9]"; // Biểu thức chính quy để chọn các ký tự không phải là chữ cái hoặc chữ số
            content = Regex.Replace(content, pattern, ""); // Xóa các ký tự không phải chữ cái hoặc chữ số

            return content;
        }

        public static string FormatStringToVND(this string content)
        {
            if (content == "0")
                return "0";
            string pattern = "[^0-9]";
            content = Regex.Replace(content, pattern, ""); // xóa các ký tự không phải số

            CultureInfo cul = CultureInfo.GetCultureInfo("vi-VN");
            if (!string.IsNullOrEmpty(content))
                return long.Parse(content).ToString("#,###", cul.NumberFormat).Replace(",", "."); // chuyển sang VNĐ
            else
                return "0";
        }



        public static decimal ParseStringToDecimal(this string content)
        {
            string pattern = "[^0-9]";
            content = Regex.Replace(content, pattern, ""); // xóa các ký tự không phải số

            if (!string.IsNullOrEmpty(content))
                return decimal.Parse(content); // parse to decimal
            else
                return 0;
        }


        public static bool EmailValidate(string email)
        {
            // Biểu thức xác thực địa chỉ email
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            // Kiểm tra xem email có khớp với biểu thức trên hay không
            return Regex.IsMatch(email, pattern);
        }

        public static string RemoveCharactersHtmlOrJavascriptInTextArea(this string content)
        {
            List<string> arrChar = new List<string>()
            {
                "\"", "\'", "`", "~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")",
                "-", "+", "=", "|", "\\", "{", "}", "[", "]", ":", ";", "<",
                ">", "?", "/"
            };

            // Xóa các ký tự xuất hiện trong mãng trên
            foreach (var pattern in arrChar)
            {
                content = content.Replace(pattern, "");
            }


            return content;
        }


        public static string CapFirstCharOfString(this string content)
        {
            if (string.IsNullOrEmpty(content))
                return content;

            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
            return textInfo.ToTitleCase(content.ToLower());
        }

        public static List<string> ListEmailSystem()
        {
            var listType = new List<string>()
            {
                "MailEmail", "MailPassword", "MailHost", "MailDriver", "MailPort",
                "MailSsl", "SenderEmail", "SenderName"
            };

            return listType;
        }

        public static List<string> ListGarenaSystem()
        {
            var listType = new List<string>()
            {
                "WebsiteCompany", "WebsiteTitle", "WebsiteName", "WebsiteEmail", "WebsiteAddress",
                "WebsiteDomain", "WebsitePhone", "FacebookContact", "ZaloContact", "WebsiteLogo",
                "WebsiteLogoWhite", "WebsiteFavicon"
            };

            return listType;
        }

        public static List<string> ListEmailUserConfig()
        {
            var listType = new List<string>()
            {
                "MailEmail", "MailPassword", "MailHost", "MailDriver", "MailPort",
                "MailSsl", "SenderEmail", "SenderName", "SignalEmail"
            };

            return listType;
        }

        public static List<string> ListGeneralUserInfo()
        {
            var listType = new List<string>()
            {
                "PhoneNumber", "DateOfBirth", "Company", "Gender", "Address",
                "CMND/CCCD", "FacebookContact", "ZaloContact", "Avatar"
            };

            return listType;
        }

        // Tiếng việt không dấu
        public static string VietnameseWithoutAccents(string text)
        {
            text = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char c in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    if (c == 'đ' || c == 'Đ')
                    {
                        sb.Append('d');
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }


    }
}

