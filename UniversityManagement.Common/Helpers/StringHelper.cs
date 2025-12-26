using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using Org.BouncyCastle.Asn1.X9;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Common.Helpers
{
    public static class StringHelper
    {

        //public static bool IsEmail(this string str)
        //{
        //    return new EmailAddressAttribute().IsValid(str);
        //}
        private const string _passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+])[A-Za-z\d!@#$%^&*()_+]{8,}$";

        public static class RegexPatterns
        {
            public const string NumberPlate4 = @"\d{2}[a-zA-Z].\d{4}";
            public const string NumberPlate5 = @"\d{2}[a-zA-Z].\d{3}.\d{2}";
            public const string ChassicNumber12 = @"^(?=.*[a-zA-Z0-9])(?=.*\d)[a-zA-Z\d]{25}$";
            public const string ChassicAndEngine = @"^[a-zA-Z0-9]{5,25}$";

            public const string MotoNumberPlate = @"^[1-9][0-9]([A-Za-z\u00C0-\u017F]\d|[A-Za-z\u00C0-\u017F]{2}\d|[A-Za-z\u00C0-\u017F]{2}|\d[A-Za-z\u00C0-\u017F])-((\d{3}\.\d{2})|\d{4})$";

        }
		public static List<T> Swap<T>(this List<T> list, int indexA, int indexB)
		{
			T tmp = list[indexA];
			list[indexA] = list[indexB];
			list[indexB] = tmp;
			return list;
		}

        public static bool CheckUTF8(this string input)
        {
			Regex nonAsciiRegex = new Regex(@"[^\u0000-\u007F]+");
            return nonAsciiRegex.IsMatch(input);
		}

		public static bool IsEmail(this string str)
        {
            return !string.IsNullOrWhiteSpace(str) && Regex.Match(str, @"^[\w\-\.]+@([\w-]+\.)+[\w-]{2,4}$").Success;
        }
        public static bool IsPhoneNumber(this string str)
        {
            return !string.IsNullOrWhiteSpace(str) && (Regex.Match(str, @"^(0[0-9]{9})$").Success || Regex.Match(str, @"^(84[1-9])+([0-9]{8})$").Success);
        }
        public static string RandomString(int length)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string RandomNumber(int length)
        {
            Random random = new Random();
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }
        public static bool IsUserName(this string str)
        {
            string pattern = "^[A-Za-z0-9.@!#_-]{6,40}$";
            return Regex.IsMatch(str, pattern);
        }
        public static bool IsGender(this string str)
        {
            var regex = new Regex("^0$|^1$|^2$|^M$|^F$|^FEMALE$|^MALE$|^NONE$", RegexOptions.IgnoreCase);
            return !string.IsNullOrWhiteSpace(str) && regex.IsMatch(str.ToUpper());
        }
        public static string ToVNGender(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return Gender.None.GetDisplayName();
            var male = new List<string>() { "m", "male", "nam", "0" };
            var female = new List<string>() { "f", "female", "nu", "nữ", "1" };
            str = str.Trim().ToLower();
            if (male.Contains(str))
                return Gender.Male.GetDisplayName();
            if (female.Contains(str))
                return Gender.Female.GetDisplayName();

            return Gender.None.GetDisplayName();
        } 
        public static string ToGenderString(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return Gender.None.GetDisplayName();
            var male = new List<string>() { "m", "male", "nam", "0" };
            var female = new List<string>() { "f", "female", "nu", "nữ", "1" };
            str = str.Trim().ToLower();
            if (male.Contains(str))
                return Gender.Male.ToString();
            if (female.Contains(str))
                return Gender.Female.ToString();
            return "";
        }
        public static string ToMBDefaultUserName(this string str)
        {
            var usernameArray = str.Split("@");
            if (usernameArray.LastOrDefault() == "MBDEFAULT")
                return str;
            return $"{str}@MBDEFAULT";
        }
        public static bool IsValidName(this string str)
        {
            return Regex.Match(str, @"^[a-zA-ZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóõỏọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ\s]{1,255}$").Success;
        }
        public static bool CheckBadPassword(this string password)
        {
            return Regex.IsMatch(password, _passwordPattern);
        }

        public static bool CheckBadPasswordNumber(this string password)
        {
            var arrayPassword = password.ToArray().Select(x => int.Parse(x.ToString()));

            var v = arrayPassword.Take(3);
            var v1 = arrayPassword.Skip(v.Count()).Take(3);
            var r1 = v.Zip(v.Skip(1), (a, b) => (a < b ? a + 1 : a - 1) == b).All(x => x)
                     || v.Zip(v.Skip(1), (a, b) => a == b).All(x => x);
            var r2 = v1.Zip(v1.Skip(1), (a, b) => (a < b ? a + 1 : a - 1) == b).All(x => x)
                     || v1.Zip(v1.Skip(1), (a, b) => a == b).All(x => x);

            if (r1 && r2)
            {
                return false;
            }
            var r3 = arrayPassword.Zip(arrayPassword.Skip(1), (a, b) => (a < b ? a + 1 : a - 1) == b).All(x => x)
                              || arrayPassword.Zip(arrayPassword.Skip(1), (a, b) => a == b).All(x => x);
            if (r3)
            {
                return false;
            }
            return true;
        }
        public static string ByteArrayToString(this byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }
        public static string ObjectToJson(this object value, bool ignore = false)
        {
            if (value == null)
                return "";
            var settings = new Newtonsoft.Json.JsonSerializerSettings
            {
                ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
                NullValueHandling = ignore ? Newtonsoft.Json.NullValueHandling.Ignore : Newtonsoft.Json.NullValueHandling.Include,
            };
            var result = Newtonsoft.Json.JsonConvert.SerializeObject(value, Newtonsoft.Json.Formatting.Indented, settings);
            return result.Replace("{", "{{").Replace("}", "}}");
        }
        public static string StringToJson(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";
            return value.Replace("{", "{{").Replace("}", "}}");
        }
        public static bool IsVNPhoneNumber(this string str)
        {
            return Regex.Match(str, @"^(84[1-9])+([0-9]{8})$").Success;
        }

        public static bool IsIdNumber(this string str)
        {
            return Regex.Match(str, @"^(?!^0+$)[a-zA-Z0-9]{8,9}$|^(?!^0+$)[a-zA-Z0-9]{12}$").Success;
        }
        public static List<string> GenerateCode(string prefix, int total)
        {
            var result = new List<string>();
            var totalLength = total.ToString().Length;
            var format = new string('0', totalLength);
            for (var index = 1; index <= total; index++)
            {
                result.Add($"{prefix.ToUpper()}{format.Remove(totalLength - index.ToString().Length, index.ToString().Length)}{index}");
            }
            return result;
        }
        public static bool IsPassword(this string str)
        {
            return Regex.Match(str, @"^[0-9]{6}$").Success;
        }
        public static string ObjectToJsonLog(this object value)
        {
            if (value == null)
                return "";
            var settings = new Newtonsoft.Json.JsonSerializerSettings
            {
                ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            };
            var result = Newtonsoft.Json.JsonConvert.SerializeObject(value, Newtonsoft.Json.Formatting.Indented, settings);
            return result.Replace("{", "{{").Replace("}", "}}");
        }
        public static string StringToJsonLog(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";
            return value.Replace("{", "{{").Replace("}", "}}");
        }
        public static T ParseEnum<T>(this string value) where T : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"Value cannot be empty for enum {typeof(T).Name}.");

            var raw = value.Trim().VNToUnsignedString().ToUpperInvariant();

            // Chỉ auto-map nếu enum có T/H/C
            var names = Enum.GetNames(typeof(T));
            bool isTHC = names.Any(n => n.Equals("T", StringComparison.OrdinalIgnoreCase))
                      && names.Any(n => n.Equals("H", StringComparison.OrdinalIgnoreCase))
                      && names.Any(n => n.Equals("C", StringComparison.OrdinalIgnoreCase));

            if (isTHC)
            {
                if (raw is "D" or "DAT") raw = "C"; // Đ/Đạt => C
                if (raw is "TOT") raw = "T";
                if (raw is "KHA") raw = "H";
            }

            if (Enum.TryParse<T>(raw, true, out var result)) return result;

            throw new ArgumentException($"Requested value '{value}' was not found in enum {typeof(T).Name}.");
        }


        public static string ToVNPhoneNumber(this string str)
        {
            return !string.IsNullOrEmpty(str) && str.Length > 9 && str.Substring(0, 1) == "0" ? "84" + str.Remove(0, 1) : str;
        }

        public static string FirstCharToLowerCase(this string str)
        {
            if (!string.IsNullOrEmpty(str) && char.IsUpper(str[0]))
                return str.Length == 1 ? char.ToLower(str[0]).ToString() : char.ToLower(str[0]) + str[1..];

            return str;
        }
        public static string ClearWhiteSpace(this string str)
        {
            return !string.IsNullOrEmpty(str) ? str.Replace(" ", "") : str;
        }
        public static string ToVNPhoneNumberDisplay(this string str)
        {
            return !string.IsNullOrEmpty(str) && str.Length > 9 && str.Substring(0, 2) == "84" ? "0" + str.Remove(0, 2) : str;
        }
        public static int CalculateTotalNumberOfPages(this int total, int pageSize)
        {
            if (total == 0 || pageSize == 0)
                return 0;
            return (int)Math.Ceiling((decimal)total / pageSize);
        }

        public static string ToPhoneNumber(this string str)
        {
            return "0" + str.Remove(0, 2);
        }
        public static string GetDisplayName<T>(this T enumerationValue)
            where T : struct
        {
            //First judge whether it is enum type data
            Type type = enumerationValue.GetType();
            if (!type.IsEnum)
            {
                throw new ArgumentException("EnumerationValue must be of Enum type", "enumerationValue");
            }

            //Find the corresponding Display Name for the enum
            MemberInfo[] member = type.GetMember(enumerationValue.ToString());
            if (member != null && member.Length > 0)
            {
                var AttributesData = member[0].GetCustomAttributesData().FirstOrDefault();

                if (AttributesData != null)
                {
                    //Pull out the value
                    return AttributesData.NamedArguments.FirstOrDefault().TypedValue.Value.ToString();
                }
            }

            //If you have no Display Name, just return the ToString of the enum
            return enumerationValue.ToString();
        }
        /// <summary>
        /// Convert decimal to VND. Ex: 100.000 -> "100.000 đ"
        /// </summary>
        /// <param name="amount">The decimal number</param>
        /// <returns>string decimal</returns>
        public static string ToVietNamDong(this decimal amount, bool withFormat = true)
        {
            var culture = CultureInfo.GetCultureInfo("vi-VN");
            if (withFormat)
            {
                return amount == 0 ? "0 đ" : amount.ToString("#,### đ", culture.NumberFormat);
            }
            else
            {
                return amount == 0 ? "0" : amount.ToString("#,###", culture.NumberFormat);
            }
        }
        public static string ToMoneySourceMBInapp(this string fundingSource)
        {

            if (fundingSource == "ACCOUNT")
                return "Tài khoản thanh toán MB";
            if (fundingSource == "CARD" || fundingSource.ToLower() == "online")
                return "Thẻ MB";
            if (fundingSource.ToLower() == "qr")
                return "Thanh toán qua QR";
            return "";
        }


        public static string FormatInt(this int input)
        {
            var culture = CultureInfo.GetCultureInfo("vi-VN");
            return input == 0 ? "0" : input.ToString("#,###", culture.NumberFormat);

        }
        public static string ComputedBenefit(long claimAmount, long percent)
        {
            long integer = claimAmount * percent / 100;
            long surplus = claimAmount * percent % 100;
            var benefit = surplus == 0 ? $"{integer}" : $"{integer}.{(surplus % 10 != 0 ? surplus : surplus / 10)}";
            return benefit;
        }

        public static string GetDescription<T>(this T enumerationValue)
            where T : struct
        {
            var type = enumerationValue.GetType();
            if (!type.IsEnum)
            {
                throw new ArgumentException($"{nameof(enumerationValue)} must be of Enum type", nameof(enumerationValue));
            }
            var memberInfo = type.GetMember(enumerationValue.ToString());
            if (memberInfo.Length > 0)
            {
                var attrs = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attrs.Length > 0)
                {
                    return ((DescriptionAttribute)attrs[0]).Description;
                }
            }
            return enumerationValue.ToString();
        }
        public static class PasswordGenerator
        {
            /// <summary>
            /// Generates a random password based on the rules passed in the parameters
            /// </summary>
            /// <param name="includeLowercase">Bool to say if lowercase are required</param>
            /// <param name="includeUppercase">Bool to say if uppercase are required</param>
            /// <param name="includeNumeric">Bool to say if numerics are required</param>
            /// <param name="includeSpecial">Bool to say if special characters are required</param>
            /// <param name="includeSpaces">Bool to say if spaces are required</param>
            /// <param name="lengthOfPassword">Length of password required. Should be between 8 and 128</param>
            /// <returns></returns>
            public static string GeneratePassword(bool includeLowercase, bool includeUppercase, bool includeNumeric, bool includeSpecial, bool includeSpaces, int lengthOfPassword)
            {
                return GeneratePassword();
                //const int MAXIMUM_IDENTICAL_CONSECUTIVE_CHARS = 2;
                //const string LOWERCASE_CHARACTERS = "abcdefghijklmnopqrstuvwxyz";
                //const string UPPERCASE_CHARACTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                //const string NUMERIC_CHARACTERS = "0123456789";
                //const string SPECIAL_CHARACTERS = @"!#$%&*@\";
                //const string SPACE_CHARACTER = " ";
                //const int PASSWORD_LENGTH_MIN = 8;
                //const int PASSWORD_LENGTH_MAX = 128;

                //if (lengthOfPassword < PASSWORD_LENGTH_MIN || lengthOfPassword > PASSWORD_LENGTH_MAX)
                //{
                //    return "Password length must be between 8 and 128.";
                //}

                //string characterSet = "";

                //if (includeLowercase)
                //{
                //    characterSet += LOWERCASE_CHARACTERS;
                //}

                //if (includeUppercase)
                //{
                //    characterSet += UPPERCASE_CHARACTERS;
                //}

                //if (includeNumeric)
                //{
                //    characterSet += NUMERIC_CHARACTERS;
                //}

                //if (includeSpecial)
                //{
                //    characterSet += SPECIAL_CHARACTERS;
                //}

                //if (includeSpaces)
                //{
                //    characterSet += SPACE_CHARACTER;
                //}

                //char[] password = new char[lengthOfPassword];
                //int characterSetLength = characterSet.Length;

                //Random random = new Random();
                //for (int characterPosition = 0; characterPosition < lengthOfPassword; characterPosition++)
                //{
                //    password[characterPosition] = characterSet[random.Next(characterSetLength - 1)];

                //    bool moreThanTwoIdenticalInARow =
                //        characterPosition > MAXIMUM_IDENTICAL_CONSECUTIVE_CHARS
                //        && password[characterPosition] == password[characterPosition - 1]
                //        && password[characterPosition - 1] == password[characterPosition - 2];

                //    if (moreThanTwoIdenticalInARow)
                //    {
                //        characterPosition--;
                //    }
                //}

                //return string.Join(null, password);
            }

            public static string GeneratePassword()
            {

                // Khởi tạo một đối tượng Random
                Random random = new Random();

                // Chuỗi chứa các ký tự có thể sử dụng để tạo mật khẩu
                string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^*()_+";

                // Tạo một StringBuilder để xây dựng mật khẩu
                StringBuilder passwordBuilder = new StringBuilder();

                // Loop để tạo mật khẩu thỏa mãn yêu cầu của biểu thức chính quy
                while (!Regex.IsMatch(passwordBuilder.ToString(), _passwordPattern))
                {
                    // Xóa nội dung cũ và bắt đầu lại
                    passwordBuilder.Clear();

                    // Thêm các ký tự ngẫu nhiên vào mật khẩu
                    for (int i = 0; i < 9; i++) // Độ dài mật khẩu có thể điều chỉnh theo nhu cầu của bạn
                    {
                        int index = random.Next(characters.Length);
                        passwordBuilder.Append(characters[index]);
                    }
                }

                return passwordBuilder.ToString();
            }
            /// <summary>
            /// Checks if the password created is valid
            /// </summary>
            /// <param name="includeLowercase">Bool to say if lowercase are required</param>
            /// <param name="includeUppercase">Bool to say if uppercase are required</param>
            /// <param name="includeNumeric">Bool to say if numerics are required</param>
            /// <param name="includeSpecial">Bool to say if special characters are required</param>
            /// <param name="includeSpaces">Bool to say if spaces are required</param>
            /// <param name="password">Generated password</param>
            /// <returns>True or False to say if the password is valid or not</returns>
            public static bool PasswordIsValid(bool includeLowercase, bool includeUppercase, bool includeNumeric, bool includeSpecial, bool includeSpaces, string password)
            {
                const string REGEX_LOWERCASE = @"[a-z]";
                const string REGEX_UPPERCASE = @"[A-Z]";
                const string REGEX_NUMERIC = @"[\d]";
                const string REGEX_SPECIAL = @"([!#$%&*@\\])+";
                const string REGEX_SPACE = @"([ ])+";

                bool lowerCaseIsValid = !includeLowercase || includeLowercase && Regex.IsMatch(password, REGEX_LOWERCASE);
                bool upperCaseIsValid = !includeUppercase || includeUppercase && Regex.IsMatch(password, REGEX_UPPERCASE);
                bool numericIsValid = !includeNumeric || includeNumeric && Regex.IsMatch(password, REGEX_NUMERIC);
                bool symbolsAreValid = !includeSpecial || includeSpecial && Regex.IsMatch(password, REGEX_SPECIAL);
                bool spacesAreValid = !includeSpaces || includeSpaces && Regex.IsMatch(password, REGEX_SPACE);

                return lowerCaseIsValid && upperCaseIsValid && numericIsValid && symbolsAreValid && spacesAreValid;
            }
        }

        public static string GzipBase64(string str)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(str);

            using (var outputStream = new MemoryStream())
            {
                using (var gZipStream = new GZipStream(outputStream, CompressionMode.Compress))
                    gZipStream.Write(inputBytes, 0, inputBytes.Length);

                var outputBytes = outputStream.ToArray();

                var outputbase64 = Convert.ToBase64String(outputBytes);

                return outputbase64;
            }
        }

        public static string UnzipBase64(string str)
        {
            byte[] inputBytes = Convert.FromBase64String(str);

            using (var inputStream = new MemoryStream(inputBytes))
            using (var gZipStream = new GZipStream(inputStream, CompressionMode.Decompress))
            using (var streamReader = new StreamReader(gZipStream))
            {
                var decompressed = streamReader.ReadToEnd();

                return decompressed;
            }
        }

        public static string Base64Decode(this string base64EncodedData)
        {
            base64EncodedData = base64EncodedData.Replace("=", "").Replace(" ", "");
            int mod4 = base64EncodedData.Length % 4;
            if (mod4 > 0)
            {
                base64EncodedData += new string('=', 4 - mod4);
            }
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }
        public static string SubString(string sSource, int length)
        {
            if (string.IsNullOrEmpty(sSource))
                return string.Empty;
            if (sSource.Length <= length)
                return sSource;

            string mSource = sSource;
            int nLength = length;

            while (nLength > 0 && mSource[nLength].ToString() != " ")
            {
                nLength--;
            }

            mSource = mSource.Substring(0, nLength);
            return mSource + "...";
        }


       

        public static string VNToUnsignedString(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = input.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, string.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }

        public static Stream GenerateStreamFromString(string s)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        public static string GetControllerName(ControllerContext context)
        {
            var routeValues = context.RouteData.Values["controller"].ToString();

            return routeValues;
        }
        public static string AppendToURL(params string[] segments)
        {
            {
                return string.Join("/", segments.Select(s => s.Trim('/')));
            }
        }
        public static string? Truncate(this string? value, int maxLength, string truncationSuffix = "…")
        {
            return value?.Length > maxLength
                ? value.Substring(0, maxLength) + truncationSuffix
                : value;
        }
        public static string GetActionName(ControllerContext context)
        {
            var routeValues = context.RouteData.Values["action"].ToString();

            return routeValues;
        }
        public static string ConvertToBase64(this Stream stream)
        {
            if (stream is MemoryStream memoryStream)
            {
                return Convert.ToBase64String(memoryStream.ToArray());
            }

            var bytes = new Byte[(int)stream.Length];

            stream.Seek(0, SeekOrigin.Begin);
            stream.Read(bytes, 0, (int)stream.Length);

            return Convert.ToBase64String(bytes);
        }
        /// <summary>
        /// Map sản phẩm với mã thanh toán bên MB, lưu ý khi tích hợp sản phẩm mới
        /// </summary>
        /// <param name="productCode"></param>
        /// <returns></returns>

      

        public static string MD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // Convert each byte to a hexadecimal string
                }

                return sb.ToString();
            }
        }
        public static string SHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert the input string to a byte array
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // Compute the hash
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                // Convert the hash to a hexadecimal string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

		public static string FindMatchingSubstring(this string str1, string str2)
		{
			// Tìm độ dài nhỏ nhất của hai chuỗi để tránh lỗi vượt quá giới hạn chỉ mục
			int minLength = Math.Min(str1.Length, str2.Length);
			string matchingSubstring = string.Empty;

			// Dùng StringBuilder để tăng hiệu năng khi xây dựng chuỗi
			var stringBuilder = new System.Text.StringBuilder();

			// So sánh từng ký tự tại các vị trí tương ứng
			for (int i = 0; i < minLength; i++)
			{
				if (str1[i] == str2[i])
				{
					// Nếu ký tự giống nhau, thêm vào StringBuilder
					stringBuilder.Append(str1[i]);
				}
				else
				{
					// Nếu không giống nhau, ngắt chuỗi và thoát vòng lặp
					break;
				}
			}

			matchingSubstring = stringBuilder.ToString();
			return matchingSubstring;
		}
        public static bool CheckAcademicYear(string academicYear)
        {
            if (string.IsNullOrWhiteSpace(academicYear))
                return false;

            // Format: yyyy-yyyy
            var parts = academicYear.Split('-', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2
                || !int.TryParse(parts[0], out int startYear)
                || !int.TryParse(parts[1], out int endYear))
            {
                return false;
            }

            // Kiểm tra logic năm học
            if (endYear - startYear != 1)
            {
                return false;
            }

            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            // Xác định năm học hiện tại
            // Nếu tháng >= 9 thì đang thuộc vào năm academicStart = currentYear
            // Nếu tháng < 9 thì academicStart = currentYear - 1
            int currentAcademicStart = currentMonth >= 9 ? currentYear : currentYear - 1;

            if (startYear < currentAcademicStart)
                return false;

            return true;
        }

        public static string GetCurrentAcademicYear()
        {
            var now = DateTime.Now;
            int year = now.Month >= 9 ? now.Year : now.Year - 1;
            return $"{year}-{year + 1}";
        }
    }
}
