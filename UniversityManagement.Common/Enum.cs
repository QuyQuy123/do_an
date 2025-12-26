using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace UniversityManagement.Common
{

    [AttributeUsage(AttributeTargets.Enum)]
    public class EnumAppAttribute : Attribute
    {
        public string Description { get; }
        public bool Ignore { get; }

        public EnumAppAttribute(string description)
        {
            Description = description;
        }
        public EnumAppAttribute(bool ignore)
        {
            Ignore = ignore;
        }
    }

    public struct ConvertEnum
    {
        public int Value
        {
            get;
            set;
        }
        public string Text
        {
            get;
            set;
        }
    }
	public enum MessageType
	{
		CreatedPolicy = 0,
		Notify = 1
	}
    
    public enum AuditType
    {
        Added = 0,
        Deleted = 1,
        Modified = 2
	}
    

    [EnumApp("Giới tính")]
    public enum Gender
    {
        [Display(Name = "Nam")]
        [Description("Nam")]
        Male = 0,
        [Display(Name = "Nữ")]
        [Description("Nữ")]
        Female = 1,
        [Display(Name = "Chưa có thông tin")]
        [Description("Chưa có thông tin")]
        None = 2
    }

    [EnumApp("Level")]
    public enum Level
    {
        [Display(Name = "Chưa hoàn thành")]
        [Description("Chưa hoàn thành")]
        C = 0,
        [Display(Name = "Hoàn thành")]
        [Description("Hoàn thành")]
        H = 1,
        [Display(Name = "Hoàn thành tốt")]
        [Description("Hoàn thành tốt")]
        T = 2
    }

    [EnumApp("SubjectType")]
    public enum SubjectType
    {
        [Display(Name = "Môn học")]
        [Description("Môn học")]
        Subject = 0,
        [Display(Name = "Tiêu chí khác")]
        [Description("Tiêu chí khác")]
        OtherCriteria = 1,
        [Display(Name = "Nhận xét")]
        [Description("Nhận xét")]
        Comment = 2,
    }

    [EnumApp("FeedbackType")]
    public enum FeedbackType
    {
        [Display(Name = "Phản hồi về học phí")]
        [Description("Phản hồi về học phí")]
        Tuition = 0,
        [Display(Name = "Phản hồi về giáo viên")]
        [Description("Phản hồi về giáo viên")]
        Teacher = 1,
        [Display(Name = "Phản hồi về cơ sở vật chất")]
        [Description("Phản hồi về cơ sở vật chất")]
        Facilities = 2,
        [Display(Name = "Khác")]
        [Description("Khác")]
        Other = 3,
    }

    [EnumApp("ApplicationFormType")]

    public enum ApplicationFormType
    {
        [Display(Name = "Đơn xin nghỉ học")]
        [Description("Đơn xin nghỉ học")]
        RollCallComplaint = 0,

        [Display(Name = "Đơn xin đổi lớp")]
        [Description("Đơn xin đổi lớp")]
        AppealApplication = 1,

        [Display(Name = "Đơn xin chuyển trường")]
        [Description("Đơn xin chuyển trường")]
        CourseReserveForm = 2,

        [Display(Name = "Đơn xin bảo lưu kết quả học tập")]
        [Description("Đơn xin bảo lưu kết quả học tập")]
        StudentRefundForm = 3,

        [Display(Name = "Đơn đăng ký ăn bán trú")]
        [Description("Đơn đăng ký ăn bán trú")]
        BoardingMealRegistration = 4
    }


    [EnumApp("ApplicationFormStatus")]
    public enum ApplicationFormStatus
    {
        [Display(Name = "Đang xử lý")]
        [Description("Đang xử lý")]
        Progress = 0,
        [Display(Name = "Đã duyệt")]
        [Description("Đã duyệt")]
        Approved = 1,
        [Display(Name = "Từ chối")]
        [Description("Từ chối")]
        Reject = 2,
    }

    [EnumApp("FeedbackStatus")]
    public enum FeedbackStatus
    {
        [Display(Name = "Đang xử lý")]
        [Description("Đang xử lý")]
        Progress = 0,
        [Display(Name = "Đã duyệt")]
        [Description("Đã duyệt")]
        Approved = 1,
        [Display(Name = "Từ chối")]
        [Description("Từ chối")]
        Reject = 2,
    }

    [EnumApp("NotificationType")]
    public enum NotificationType
    {
        [Display(Name = "Tin nhắn")]
        [Description("Tin nhắn")]
        Message = 0,
        [Display(Name = "Bài tập")]
        [Description("Bài tập")]
        Homework = 1,
        [Display(Name = "Phản hồi")]
        [Description("Phản hồi")]
        Feedback = 2,
        [Display(Name = "Đơn từ")]
        [Description("Đơn từ")]
        ApplicationForm = 3,
        [Display(Name = "Phí")]
        [Description("Phí")]
        Payment = 4,
        [Display(Name = "Đăng Ký Ăn Trưa")]
        [Description("Đăng Ký Ăn Trưa")]
        LunchRegistration = 4,
    }

    [EnumApp("PaymentStatus")]
    public enum PaymentStatus
    {
        [Display(Name = "Chưa thanh toán")]
        [Description("Chưa thanh toán")]
        UnPaid = 0,
        [Display(Name = "Đã thanh toán")]
        [Description("Đã thanh toán")]
        Paid = 1,
    }
    [EnumApp("PaymentType")]
    public enum PaymentType
    {
        [Display(Name = "Thanh toán học phí")]
        [Description("Thanh toán học phí")]
        Tuition = 0,
        [Display(Name = "Thanh toán ăn trưa")]
        [Description("Thanh toán ăn trưa")]
        Lunch = 1,
    }
    public enum GenderApply
    {
        [Display(Name = "Tất cả")]
        [Description("Tất cả")]
        All = 0,
        [Display(Name = "Nam")]
        [Description("Nam")]
        Male = 1,
        [Display(Name = "Nữ")]
        [Description("Nữ")]
        Female = 2
    }
 
    public enum LoginStatus
    {
        Succeeded,
        RequiresTwoFactor,
        IsLockedOut,
        NotVerify,
        Error,
        None
    }

    public enum RegisterStatus
    {
        Succeeded,
        ExistUser,
        NotVerify,
        None
    }

    
    public enum FileExtension
    {
        [Display(Name = "Tệp tin")]
        Document = 0,
        [Display(Name = "Ảnh")]
        Image = 1
    }
   

    public enum SysAdminType
    {
     
        [Display(Name = "Khách hàng")]
        Customer = 2
    }

   

    public enum Phone
    {
        [Display(Name = "+84")] phone_84 = 84,
        //[Display(Name = "+1")] phone_1 = 1,
        //[Display(Name = "+7")] phone_7 = 7,
        //[Display(Name = "+20")] phone_20 = 20,
        //[Display(Name = "+27")] phone_27 = 27,
        //[Display(Name = "+30")] phone_30 = 30,
        //[Display(Name = "+31")] phone_31 = 31,
        //[Display(Name = "+32")] phone_32 = 32,
        //[Display(Name = "+33")] phone_33 = 33,
        //[Display(Name = "+34")] phone_34 = 34,
        //[Display(Name = "+36")] phone_36 = 36,
        //[Display(Name = "+39")] phone_39 = 39,
        //[Display(Name = "+40")] phone_40 = 40,
        //[Display(Name = "+41")] phone_41 = 41,
        //[Display(Name = "+43")] phone_43 = 43,
        //[Display(Name = "+44")] phone_44 = 44,
        //[Display(Name = "+45")] phone_45 = 45,
        //[Display(Name = "+46")] phone_46 = 46,
        //[Display(Name = "+47")] phone_47 = 47,
        //[Display(Name = "+48")] phone_48 = 48,
        //[Display(Name = "+49")] phone_49 = 49,
        //[Display(Name = "+51")] phone_51 = 51,
        //[Display(Name = "+52")] phone_52 = 52,
        //[Display(Name = "+53")] phone_53 = 53,
        //[Display(Name = "+54")] phone_54 = 54,
        //[Display(Name = "+55")] phone_55 = 55,
        //[Display(Name = "+56")] phone_56 = 56,
        //[Display(Name = "+57")] phone_57 = 57,
        //[Display(Name = "+58")] phone_58 = 58,
        //[Display(Name = "+60")] phone_60 = 60,
        //[Display(Name = "+61")] phone_61 = 61,
        //[Display(Name = "+62")] phone_62 = 62,
        //[Display(Name = "+63")] phone_63 = 63,
        //[Display(Name = "+64")] phone_64 = 64,
        //[Display(Name = "+65")] phone_65 = 65,
        //[Display(Name = "+66")] phone_66 = 66,
        //[Display(Name = "+76")] phone_76 = 76,
        //[Display(Name = "+77")] phone_77 = 77,
        //[Display(Name = "+81")] phone_81 = 81,
        //[Display(Name = "+82")] phone_82 = 82,
        //[Display(Name = "+86")] phone_86 = 86,
        //[Display(Name = "+90")] phone_90 = 90,
        //[Display(Name = "+91")] phone_91 = 91,
        //[Display(Name = "+92")] phone_92 = 92,
        //[Display(Name = "+93")] phone_93 = 93,
        //[Display(Name = "+94")] phone_94 = 94,
        //[Display(Name = "+95")] phone_95 = 95,
        //[Display(Name = "+98")] phone_98 = 98,
        //[Display(Name = "+212")] phone_212 = 212,
        //[Display(Name = "+213")] phone_213 = 213,
        //[Display(Name = "+216")] phone_216 = 216,
        //[Display(Name = "+218")] phone_218 = 218,
        //[Display(Name = "+220")] phone_220 = 220,
        //[Display(Name = "+221")] phone_221 = 221,
        //[Display(Name = "+222")] phone_222 = 222,
        //[Display(Name = "+223")] phone_223 = 223,
        //[Display(Name = "+224")] phone_224 = 224,
        //[Display(Name = "+225")] phone_225 = 225,
        //[Display(Name = "+226")] phone_226 = 226,
        //[Display(Name = "+227")] phone_227 = 227,
        //[Display(Name = "+228")] phone_228 = 228,
        //[Display(Name = "+229")] phone_229 = 229,
        //[Display(Name = "+230")] phone_230 = 230,
        //[Display(Name = "+231")] phone_231 = 231,
        //[Display(Name = "+232")] phone_232 = 232,
        //[Display(Name = "+233")] phone_233 = 233,
        //[Display(Name = "+234")] phone_234 = 234,
        //[Display(Name = "+235")] phone_235 = 235,
        //[Display(Name = "+236")] phone_236 = 236,
        //[Display(Name = "+237")] phone_237 = 237,
        //[Display(Name = "+238")] phone_238 = 238,
        //[Display(Name = "+239")] phone_239 = 239,
        //[Display(Name = "+240")] phone_240 = 240,
        //[Display(Name = "+241")] phone_241 = 241,
        //[Display(Name = "+242")] phone_242 = 242,
        //[Display(Name = "+243")] phone_243 = 243,
        //[Display(Name = "+244")] phone_244 = 244,
        //[Display(Name = "+245")] phone_245 = 245,
        //[Display(Name = "+246")] phone_246 = 246,
        //[Display(Name = "+247")] phone_247 = 247,
        //[Display(Name = "+248")] phone_248 = 248,
        //[Display(Name = "+249")] phone_249 = 249,
        //[Display(Name = "+250")] phone_250 = 250,
        //[Display(Name = "+251")] phone_251 = 251,
        //[Display(Name = "+252")] phone_252 = 252,
        //[Display(Name = "+253")] phone_253 = 253,
        //[Display(Name = "+254")] phone_254 = 254,
        //[Display(Name = "+255")] phone_255 = 255,
        //[Display(Name = "+256")] phone_256 = 256,
        //[Display(Name = "+257")] phone_257 = 257,
        //[Display(Name = "+258")] phone_258 = 258,
        //[Display(Name = "+260")] phone_260 = 260,
        //[Display(Name = "+261")] phone_261 = 261,
        //[Display(Name = "+262")] phone_262 = 262,
        //[Display(Name = "+263")] phone_263 = 263,
        //[Display(Name = "+264")] phone_264 = 264,
        //[Display(Name = "+265")] phone_265 = 265,
        //[Display(Name = "+266")] phone_266 = 266,
        //[Display(Name = "+267")] phone_267 = 267,
        //[Display(Name = "+268")] phone_268 = 268,
        //[Display(Name = "+269")] phone_269 = 269,
        //[Display(Name = "+297")] phone_297 = 297,
        //[Display(Name = "+298")] phone_298 = 298,
        //[Display(Name = "+299")] phone_299 = 299,
        //[Display(Name = "+350")] phone_350 = 350,
        //[Display(Name = "+351")] phone_351 = 351,
        //[Display(Name = "+352")] phone_352 = 352,
        //[Display(Name = "+353")] phone_353 = 353,
        //[Display(Name = "+354")] phone_354 = 354,
        //[Display(Name = "+355")] phone_355 = 355,
        //[Display(Name = "+356")] phone_356 = 356,
        //[Display(Name = "+357")] phone_357 = 357,
        //[Display(Name = "+358")] phone_358 = 358,
        //[Display(Name = "+359")] phone_359 = 359,
        //[Display(Name = "+370")] phone_370 = 370,
        //[Display(Name = "+371")] phone_371 = 371,
        //[Display(Name = "+372")] phone_372 = 372,
        //[Display(Name = "+373")] phone_373 = 373,
        //[Display(Name = "+374")] phone_374 = 374,
        //[Display(Name = "+375")] phone_375 = 375,
        //[Display(Name = "+376")] phone_376 = 376,
        //[Display(Name = "+377")] phone_377 = 377,
        //[Display(Name = "+378")] phone_378 = 378,
        //[Display(Name = "+380")] phone_380 = 380,
        //[Display(Name = "+381")] phone_381 = 381,
        //[Display(Name = "+385")] phone_385 = 385,
        //[Display(Name = "+386")] phone_386 = 386,
        //[Display(Name = "+387")] phone_387 = 387,
        //[Display(Name = "+389")] phone_389 = 389,
        //[Display(Name = "+420")] phone_420 = 420,
        //[Display(Name = "+421")] phone_421 = 421,
        //[Display(Name = "+423")] phone_423 = 423,
        //[Display(Name = "+442")] phone_442 = 442,
        //[Display(Name = "+500")] phone_500 = 500,
        //[Display(Name = "+501")] phone_501 = 501,
        //[Display(Name = "+502")] phone_502 = 502,
        //[Display(Name = "+503")] phone_503 = 503,
        //[Display(Name = "+504")] phone_504 = 504,
        //[Display(Name = "+505")] phone_505 = 505,
        //[Display(Name = "+506")] phone_506 = 506,
        //[Display(Name = "+507")] phone_507 = 507,
        //[Display(Name = "+509")] phone_509 = 509,
        //[Display(Name = "+590")] phone_590 = 590,
        //[Display(Name = "+591")] phone_591 = 591,
        //[Display(Name = "+592")] phone_592 = 592,
        //[Display(Name = "+593")] phone_593 = 593,
        //[Display(Name = "+594")] phone_594 = 594,
        //[Display(Name = "+595")] phone_595 = 595,
        //[Display(Name = "+596")] phone_596 = 596,
        //[Display(Name = "+597")] phone_597 = 597,
        //[Display(Name = "+598")] phone_598 = 598,
        //[Display(Name = "+599")] phone_599 = 599,
        //[Display(Name = "+673")] phone_673 = 673,
        //[Display(Name = "+675")] phone_675 = 675,
        //[Display(Name = "+676")] phone_676 = 676,
        //[Display(Name = "+677")] phone_677 = 677,
        //[Display(Name = "+678")] phone_678 = 678,
        //[Display(Name = "+679")] phone_679 = 679,
        //[Display(Name = "+680")] phone_680 = 680,
        //[Display(Name = "+682")] phone_682 = 682,
        //[Display(Name = "+684")] phone_684 = 684,
        //[Display(Name = "+685")] phone_685 = 685,
        //[Display(Name = "+687")] phone_687 = 687,
        //[Display(Name = "+688")] phone_688 = 688,
        //[Display(Name = "+689")] phone_689 = 689,
        //[Display(Name = "+692")] phone_692 = 692,
        //[Display(Name = "+808")] phone_808 = 808,
        //[Display(Name = "+850")] phone_850 = 850,
        //[Display(Name = "+852")] phone_852 = 852,
        //[Display(Name = "+853")] phone_853 = 853,
        //[Display(Name = "+855")] phone_855 = 855,
        //[Display(Name = "+856")] phone_856 = 856,
        //[Display(Name = "+880")] phone_880 = 880,
        //[Display(Name = "+886")] phone_886 = 886,
        //[Display(Name = "+960")] phone_960 = 960,
        //[Display(Name = "+961")] phone_961 = 961,
        //[Display(Name = "+962")] phone_962 = 962,
        //[Display(Name = "+963")] phone_963 = 963,
        //[Display(Name = "+964")] phone_964 = 964,
        //[Display(Name = "+965")] phone_965 = 965,
        //[Display(Name = "+966")] phone_966 = 966,
        //[Display(Name = "+967")] phone_967 = 967,
        //[Display(Name = "+968")] phone_968 = 968,
        //[Display(Name = "+971")] phone_971 = 971,
        //[Display(Name = "+972")] phone_972 = 972,
        //[Display(Name = "+973")] phone_973 = 973,
        //[Display(Name = "+974")] phone_974 = 974,
        //[Display(Name = "+975")] phone_975 = 975,
        //[Display(Name = "+976")] phone_976 = 976,
        //[Display(Name = "+977")] phone_977 = 977,
        //[Display(Name = "+992")] phone_992 = 992,
        //[Display(Name = "+993")] phone_993 = 993,
        //[Display(Name = "+994")] phone_994 = 994,
        //[Display(Name = "+995")] phone_995 = 995,
        //[Display(Name = "+996")] phone_996 = 996,
        //[Display(Name = "+998")] phone_998 = 998,
        //[Display(Name = "+1264")] phone_1264 = 1264,
        //[Display(Name = "+1268")] phone_1268 = 1268,
        //[Display(Name = "+1284")] phone_1284 = 1284,
        //[Display(Name = "+1340")] phone_1340 = 1340,
        //[Display(Name = "+1345")] phone_1345 = 1345,
        //[Display(Name = "+1473")] phone_1473 = 1473,
        //[Display(Name = "+1649")] phone_1649 = 1649,
        //[Display(Name = "+1664")] phone_1664 = 1664,
        //[Display(Name = "+1670")] phone_1670 = 1670,
        //[Display(Name = "+1671")] phone_1671 = 1671,
        //[Display(Name = "+1758")] phone_1758 = 1758,
        //[Display(Name = "+1767")] phone_1767 = 1767,
        //[Display(Name = "+1784")] phone_1784 = 1784,
        //[Display(Name = "+1787")] phone_1787 = 1787,
        //[Display(Name = "+1939")] phone_1939 = 1939,
        //[Display(Name = "+1809")] phone_1809 = 1809,
        //[Display(Name = "+1829")] phone_1829 = 1829,
        //[Display(Name = "+1849")] phone_1849 = 1849,
        //[Display(Name = "+1868")] phone_1868 = 1868,
        //[Display(Name = "+1869")] phone_1869 = 1869,
        //[Display(Name = "+1876")] phone_1876 = 1876
    }

    public enum OTPType
    {
        //OTP loại 1 (nhỏ hơn 20)
        RegisterCustomer = 0,
        ConfirmPayment = 1,

        

        ForgotPassword = 51
    }

    public enum ErrorMessage
    {
        //OTP
        [Display(Name = "Gửi OTP thành công.")]
        OTP00,
        [Display(Name = "Có lỗi khi gửi OTP.")]
        OTP01,
        [Display(Name = "OTP đã được gửi từ trước.")]
        OTP02,
        [Display(Name = "Xác thực OTP không thành công.")]
        OTP03,
        [Display(Name = "Kiểm tra OTP thành công.")]
        OTP04,
        [Display(Name = "OTP đã hết hiệu lực.")]
        OTP05,
        [Display(Name = "OTPType không hợp lệ")]
        OTP06,
        [Display(Name = "Cần nhập captcha để lấy OTP")]
        OTP07,
        [Display(Name = "Mã OTP không hợp lệ")]
        OTP08,
        [Display(Name = "Sai mã OTP")]
        OTP09,

     
        //User
        [Display(Name = "Kiểm tra người dùng thành công.")]
        US00,
        [Display(Name = "Có lỗi khi tìm kiếm người dùng.")]
        US01,
        [Display(Name = "Người dùng không đủ điều kiện tham gia.")]
        US02,
        [Display(Name = "Có lỗi khi kiểm tra thông tin người dùng.")]
        US03,
        [Display(Name = "Thông tin người dùng không hợp lệ.")]
        US04,
        [Display(Name = "Khách hàng không tồn tại.")]
        US06,
        [Display(Name = "Vui lòng nhập số điện thoại")]
        US07,
        [Display(Name = "Vui lòng nhập họ tên")]
        US08,
        [Display(Name = "Vui lòng nhập chữ hoa, chữ thường, có dấu, không quá 255 kí tự")]
        US23,
        [Display(Name = "Vui lòng nhập ngày, tháng, năm sinh")]
        US09,
        [Display(Name = "Ngày sinh không hợp lệ")]
        US21,
        [Display(Name = "Vui lòng nhập giới tính")]
        US10,
        [Display(Name = "Vui lòng nhập Email")]
        US11,
        [Display(Name = "Email không đúng định dạng")]
        US12,
        [Display(Name = "Vui lòng nhập CMT/CCCD/Passport")]
        US13,
        [Display(Name = "CMT/CCCD/Passport không đúng định dạng")]
        US14,
        [Display(Name = "Vui lòng nhập địa chỉ.")]
        US15,
        [Display(Name = "Vui lòng nhập Mật khẩu")]
        US16,
        [Display(Name = "Mật khẩu phải bao gồm 6 chữ số")]
        US17,
        [Display(Name = "Người dùng đã tồn tại")]
        US18,
        [Display(Name = "Email đã tồn tại")]
        US19,
        [Display(Name = "Xin lỗi! Người dùng đã tồn tại, vui lòng thử lại số điện thoại, số chứng minh thư, số căn cước công dân hoặc email khác")]
        US20,
        [Display(Name = "Thuê bao của Quý khách đang không hoạt động")]
        US22,
        [Display(Name = "Token invalid")]
        US23_E,
        [Display(Name = "Không tìm thấy tài khoản khách hàng")]
        US24,
        [Display(Name = "Tạo người dùng thất bại")]
        US25,
        [Display(Name = "Số điện thoại người mua đã tồn tại tài khoản trên hệ thống Bảo hiểm điện tử với thông tin khác. Vui lòng xem lại thông tin người mua hoặc liên hệ Admin để kiểm tra.")]
        US26,

        [Display(Name = "Có lỗi khi lấy thông tin thành viên gia đình, vui lòng thử lại sau")]
        FM01,

    }

   
    public enum LogSeverity
    {
        Info,
        Warn,
        Error,
        Fatal,
        Debug,
        Trace
    }

    public enum Device
    {
        [Display(Name = "Mobile")]
        Mobile = 0,
        [Display(Name = "Tablet")]
        Tablet = 1,
        [Display(Name = "Desktop")]
        Desktop = 2,
        [Display(Name = "Origin")]
        Origin = 3
    }
  
    public enum TokenStatus
    {
        [Display(Name = "Chưa đăng ký")]
        Inactive = 0,
        [Display(Name = "Hoạt động")]
        Active = 1,
        [Display(Name = "Đã huỷ")]
        Cancelled = 2,
    }
    

   
}
