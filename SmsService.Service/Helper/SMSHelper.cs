using System.Text.RegularExpressions;
using System.Text;

namespace SmsService.Service.Helper
{
    public static class SMSHelper
    {
        public static string SendMessageError(string error)
        {
            return error;
            switch (error)
            {
                case "Authenticate: Cp_code: NULL_OR_BLANK": return "Thiếu thông tin cp_code";
                case "Authenticate: CP_CODE_NOT_FOUND0": return "Thiếu thông tin cp_code";
                case "Authenticate: UserName: NULL_OR_BLANK": return "Thiếu thông tin user_name";
                case "Authenticate: Password: NULL_OR_BLANK": return "Thiếu thông tin password";
                case "CP_CODE_NOT_FOUND": return "Thông tin cp_code không chính xác";
                case "Authenticate: WRONG_INFORMATION_AUTHENTICATE": return "Thông tin user/pass không chính xác";
                case "Authenticate: IP_INVALID (YOUR IP: XXXX)": return "IP XXXX của hệ thống bạn đang gửi tin chưa được đăng ký whitelist.";
                case "Check RequestID: NULL_OR_BLANK": return "Thiếu thông tin RequestID";
                case "Check RequestID: REQUEST_ID_NOT_NUMBER": return "RequestID không đúng";
                case "Check UserID: NULL_OR_BLANK": return "Thiếu thông tin UserID";
                case "Check ReceiverID: NULL_OR_BLANK": return "Thiếu thông tin ReceiverID";
                case "Check ReceiverID: FORMAT_ERROR": return "ReceiverID không đúng";
                case "UserID_NOT_EQUAL_ReceiverID": return "UserID và ReceiverID phải giống nhau";
                case "Unable to check telco from input receiver": return "Không xác định được nhà mạng của thuê bao (do ReceiverID sai)";
                case "Length of ReceiverID is invalid.": return "ReceiveID không đúng (sai độ dài)";
                case "Check ServiceID: DUPLICATE MESSAGE": return "Tin nhắn bị lặp";
                case "Check ServiceID: ALIAS_INVALID:TELCO=XX": return "Sai thương hiệu hoặc thương hiệu chưa được khai báo cho nhà mạng tương ứng với thuê bao, XX là nhà mạng của thuê bao (VT: Viettel, VN: Vinaphone, MB: Mobiphone, VM: Vietnammobile)";
                case "Check CommandCode: NULL_OR_BLANK": return "Thiếu thông tin command_code";
                case "Check CommandCode: COMMAND_CODE_ERROR": return "Sai command_code";
                case "Check Content: NULL_OR_BLANK": return "Không có nội dung tin nhắn";
                case "Check Content: MAXLENGTH_LIMIT_XXXX_BYTE (YOUR_CONTENT: YY BYTE)": return "Độ dài tin vượt quá giới hạn (XXXX: số byte tối đa, YY là số byte nội dung tin mà bạn nhập)";
                case "Check Content: MSG_ERROR_CONTAIN_BLACKLIST": return "Nội dung chứa từ ngữ bị chặn";
                case "Check information error": return "Lỗi chung hệ thống";
                case "Check template: CONTENT_NOT_MATCH_TEMPLATE": return "Lỗi sai định dạng mẫu tin nhắn";
                default:
                    break;
            }
            return null;
        }
        public static string ToVNPhoneNumber(this string str)
        {
            return !string.IsNullOrEmpty(str) && str.Length > 9 && str.Substring(0, 1) == "0" ? "84" + str.Remove(0, 1) : str;
        }
        public static string VNToUnsignedString(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = input.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, string.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }
        public static long EpochTime(this DateTime value)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan elapsedTime = value - epoch;
            return (long)elapsedTime.TotalSeconds;

        }

    }
}
