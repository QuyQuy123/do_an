using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public enum ErrorMessage
{
    [Display(Name = "Lỗi hệ thống.")]
    SYS01,
    /// <summary>
    /// Sai dữ liệu đầu vào
    /// </summary>
    [Display(Name = "Sai dữ liệu đầu vào.")]
    DT01,
    [Display(Name = "Dữ liệu trường {0} không hợp lệ")] DT02,
    [Display(Name = "Có lỗi trong quá trình đăng nhập, vui lòng thử lại sau.")]
    LG01,
    [Display(Name = "Bạn đã thực hiện đăng nhập sai nhiều lần, vui lòng nhập captcha và thực hiện lại.")]
    LG02,
    [Display(Name = "Tên đăng nhập, mật khẩu không đúng.")]
    LG03,
	[Display(Name = "Tài khoản không hợp lệ.")]
    LG05,
    [Display(Name = "Tên đăng nhập hoặc mật khẩu không đúng.")]
    LG06,
    [Display(Name = "Vui lòng không chọn mật khẩu quá đơn giản.")]
    PW01,
    [Display(Name = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập lại bằng mật khẩu mới.")]
    PW02,
    [Display(Name = "Mật khẩu mới không được giống mật khẩu cũ.")]
    PW03,
    [Display(Name = "Mật khẩu nhập lại không khớp.")]
    PW04,
    [Display(Name = "Mật khẩu cũ không hợp lệ.")]
    PW05,
    [Display(Name = "Thay đổi mật khẩu thất bại.")]
    PW06,
    [Display(Name = "Mật khẩu đăng nhập đã được gửi tới số điện thoại của quý khách.")]
    PW07,
    [Display(Name = "Captcha sai. Vui lòng nhập lại.")]
    CAC01,

    /// <summary>
    //Avatar
    /// </summary>
    [Display(Name = "Thay ảnh đại diện thành công")]
    AVT01,
    [Display(Name = "Cập nhật avatar thất bại")]
    AVT02,
    [Display(Name = "Người dùng chưa có avatar")]
    AVT03,
    [Display(Name = "Định dạng file ảnh không hợp lệ")]
    AVT04,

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
    [Display(Name = "Số lần gửi mã kích hoạt đã đạt giới hạn trong ngày, vui lòng thử lại sau")]
    OTP10,
    [Display(Name = "Số điện thoại không đúng định dạng")]
    OTP11,
    [Display(Name = "Bạn đã thực hiện nhập mã OTP sai nhiều lần, vui lòng nhập captcha và thực hiện lại.")]
    OTP12,
    [Display(Name = "Captcha sai. Vui lòng nhập lại.")]
    OTP13,
    [Display(Name = "Có lỗi trong quá trình kiểm tra OTP, vui lòng thử lại sau.")]
    OTP14,
    [Display(Name = "OTP đã hết hạn do bạn nhập sai quá nhiều lần, vui lòng gửi lại mã mới")]
    OTP15,
    [Display(Name = "Nhận OTP thành công, vui lòng kiểm tra tin nhắn.")]
    OTP16,
    [Display(Name = "Mã OTP đã được gửi, vui lòng thử lại sau")]
    OTP17,
    [Display(Name = "Mã OTP hết hạn, vui lòng gửi mã mới")]
    OTP18,
    [Display(Name = "Mã kích hoạt không hợp lệ, vui lòng thử lại")]
    OTP19,

    //Advice Customer
    [Display(Name = "Gửi yêu cầu tư vấn thành công")] AC00,
    [Display(Name = "Số điện thoại đã gửi yêu cầu tư vấn, vui lòng gửi yêu cầu sau 72 giờ")] AC01,
    [Display(Name = "Có lỗi khi gửi yêu cầu tư vấn")] AC02,

    //Black list msg
    /// <summary>
    /// Tạo black list thành công.
    /// </summary>
    [Display(Name = "Tạo black list thành công.")] BL01,
    /// <summary>
    /// Tạo black list thất bại.
    /// </summary>
    [Display(Name = "Tạo black list thất bại.")] BL02,
    /// <summary>
    /// Item không tồn tại.
    /// </summary>
    [Display(Name = "Item không tồn tại.")] BL03,

   

    /// <summary>
    //User
    /// </summary>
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
    [Display(Name = "Thuê bao của Quý khách hiện đang không hoạt động. Vui lòng đảm bảo hoạt động 2 chiều và thử lại sau")]
    US22,
    [Display(Name = "Token invalid")]
    US23_E,
    [Display(Name = "Không tìm thấy tài khoản khách hàng")]
    US24,
    [Display(Name = "Xin lỗi! Hiện không thể đăng ký bằng tài khoản này, vui lòng thử lại.")]
    US25,
    [Display(Name = "Không tìm thấy user.")]
    US26,
    [Display(Name = "Cập nhật user thất bại.")]
    US27,
    [Display(Name = "Cập nhật thông tin cá nhân thành công")]
    US28,
    [Display(Name = "Người dùng không tồn tại.")]
    US29,
    /// <summary>
    /// Số điện thoại đã có tài khoản, vui lòng đăng nhập để tiếp tục.
    /// </summary>
    [Display(Name = "Số điện thoại đã có tài khoản, vui lòng đăng nhập để tiếp tục.")]
    US30,
    [Display(Name = "Vui lòng đăng nhập để thực hiện chức năng.")]
    US31,
    [Display(Name = "Số điện thoại đã có tài khoản, vui lòng đăng nhập")]
    US32,
    /// <summary>
    /// Người mua bảo hiểm cần phải từ 18 tuổi trở lên
    /// </summary>
    [Display(Name = "Người mua bảo hiểm cần phải từ 18 tuổi trở lên")]
    US33,
    [Display(Name = "Người dùng chưa tạo tài khoản")]
    US34,
    /// <summary>
    /// Số CCCD đã tồn tại tài khoản tại CBH vui lòng đăng nhập để tiếp tục thực hiện mua bảo hiểm
    /// </summary>
    [Display(Name = "Số CCCD đã tồn tại tài khoản tại CBH vui lòng đăng nhập để tiếp tục thực hiện mua bảo hiểm")]
    US35,
	[Display(Name = "Số CMND/CCCD đã tồn tại tài khoản trên hệ thống, vui lòng thử lại")]
	US36,
    [Display(Name = "Đơn hàng được tạo bởi tài khoản khác, vui lòng đăng nhập tài khoản để thanh toán")]
    US37,


   
}

