using AutoMapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MoreLinq;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Globalization;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using System.Xml.Linq;
using UniversityManagement.Business;
using UniversityManagement.Business.Common;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Infrastructure.Models;
using UniversityManagement.Infrastructure.Services;
using UniversityManagement.Infrastructure.Services.Logging;
using UniversityManagement.Models;
using UniversityManagement.Models.Client;
using UniversityManagement.Models.DTOs.Admin;
using UniversityManagement.Models.DTOs.Admin.Authorize;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.QueryModel.Client.Account;
using UniversityManagement.Models.Resources;
using ZXing;
using ZXing.Windows.Compatibility;
using static MimeDetective.Definitions.Default.FileTypes;
using static UniversityManagement.Common.Constants;
using static UniversityManagement.Common.Helpers.StringHelper;

using System.IO.Compression;
using System.Xml.Linq;

namespace UniversityManagement.Services.Services
{
    public interface IUserService
    {
        //CREATE
        Task<BaseResponse> RegisterAdminUser(NewUserViewModel model);
        Task<LoginStatus> LoginAsync(string userName, string password, bool isRemember, bool lockoutOnFailure);
        Task<bool> IsUserInRoleAsync(UserModel userModel, string roleName, string roleNameSub = null);
        bool IsSignedIn(ClaimsPrincipal user, bool isClient = false);
        Task<IEnumerable<UserModel>> GetUsersByRoleAsync(string role);
        Task<bool> IsInClaimAuthAsync(string claimName, string username);
        Task<PagingResultDto<UserAdminDto>> GetAllAdminUsers(string keyword, int pageIndex, int pageSize);
        Task<UserModel> GetCurrentUser();
        Task<SysAdminModel> GetSysAdminCurrentUser();
        Task<SysAdminModel> GetSysAdminCurrentUserForCskh();
        Task<BaseResponse> ChangePassword(ChangePasswordViewModel rq);
        //UPDATE
        Task<BaseResponse> ResetPassword(ResetPasswordViewModel model);
        Task UpdateSecurityStamp(string userName);
        Task<BaseResponse> ChangeStatus(ActiveStringModel model);

        //DELETE
        Task<List<string>> GetCurentUserRoleName();
        Task<BaseResponseNew<AuthenticationResponse>> AuthenticateAsync(ApiLoginModel rq, string ipAddress, HttpContext httpContext);

        Task<BaseResponseNew<AuthenticationResponse>> RefreshToken(string token, string ipAddress, HttpContext httpContext);

        Task RevokeToken(string token, string ipAddress, HttpContext httpContext);
        //Task<AuthenticationResponse> LoginByAdmin(LoginModel model);

        Task<EnableAuthenticatorModel> LoadSharedKeyAndQrCodeUriAsync(string userName);
        Task<bool> VerifyTwoFactorTokenAsync(UserModel userModel, string verifyCode);
        Task<IdentityResult> SetTwoFactorEnabledAsync(string userName, bool flag);
        Task<BaseResponse> TwoFactorRecoveryCodeSignInAsync(string userName, LoginWithRecoveryCodeViewModel model, string ipAddress, HttpContext httpContext);
        //Task<UserLoginResultModel> Login2FA(string userName);
        Task ResetAuthenticatorKeyAsync(string userName);
        Task<BaseResponse> Disable2FA(string id);

        Task<BaseResponse> EnableTwoFactor(EnableAuthenticatorModel model);
        Task<BaseResponse> Login2FA(LoginWith2faModel model, string ipAddress, HttpContext httpContext);
        Task<BaseResponse> GenerateNewTwoFactorRecoveryCodesAsync(string userName, int num);
        Task<PagingResultDto<UsersAdminDetail>> GetUsersAdminForAction(string searchKey, int pageIndex, int pageSize);
        //2faMVC
        Task<TwoFactorAuthenticationModel> GetTwoFactorAuthentication(UserModel userModel);
        Task<UserModel> GetTwoFactorAuthenticationUserAsync();
        Task<SignInResult> TwoFactorAuthenticatorSignInAsync(string authenticatorCode, bool rememberMe, bool rememberMachine);
        Task<UserLoginResultModel> Login2FAMVC(string userName);
        Task<SignInResult> TwoFactorRecoveryCodeSignInAsyncMVC(string recoveryCode);
        Task<BaseResponse> UpdateUser(UserModelUpdate userModel);
        Task<BaseResponse> UpdateProfile(string userId, UserModelUpdate userModel);
        Task<PagingResultDto<UserAdminDto>> GetAllUsers(string role, int? classId, string keyword, int pageIndex, int pageSize);
        Task<BaseResponseNew<List<UserAdminDto>>> GetAllParent();
        Task<BaseResponseNew<List<UserAdminDto>>> GetAllTeacher();
        Task<BaseResponseNew<UserDetailModel>> GetDetailUser(string userId);
        Task<BaseResponseNew<List<UserAdminDto>>> GetStudentByClass(int classId);
        Task<BaseResponseNew<List<UserAdminDto>>> GetParentByStudentClass(string userId, List<string> roles);

        Task<BaseResponse> ImportUsersFromExcel_EPPlus(IFormFile file, string defaultPassword, bool dryRun);
    }
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUserManager _userManager;
        private readonly IRoleManager _roleManager;
        private readonly UserManager<User> _appUserManager;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UrlEncoder _urlEncoder;
        //private readonly ILogger _logger = Log.ForContext<UserService>();
        private readonly IEmailSender _emailSender;
        private readonly SignInManager<User> _signInManager;
        private readonly JWTOptions _jwtOptions;
        protected IMongoCollection<AuthenKeyCPL> _dbAuthenCPLCollection;
        //private readonly IMongoDBContext _context;
        readonly LoggerService<UserService> _logger;

        private string _baseFileUrl = "https://file.bhviet.vn/resource";
        private string _baseUrl => _configuration.GetValue<string>("HostConfig:ClientBaseUrl");
        private const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";

        public UserService(IConfiguration configuration, IMapper mapper, IUserManager userManager, IRoleManager roleManager,
                           UserManager<User> appUserManager, IUnitOfWork unitOfWork,

                UrlEncoder urlEncoder, IEmailSender emailSender, SignInManager<User> signInManager, IOptions<JWTOptions> jwtOptions)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _roleManager = roleManager;
            _appUserManager = appUserManager;
            _configuration = configuration;
            _urlEncoder = urlEncoder;
            _emailSender = emailSender;
            _signInManager = signInManager;
            _jwtOptions = jwtOptions.Value;
            _logger = new LoggerService<UserService>();
        }
        public async Task<LoginStatus> LoginAsync(string userName, string password, bool isRemember, bool lockoutOnFailure)
        {
            try
            {
                var loginStatus = await _userManager.LoginUserAsync(userName, password, isRemember, lockoutOnFailure);
                //if (loginStatus == LoginStatus.Succeeded)
                //    _cachingService.AddEntry<string>($"Login:{userName}", _httpContextAccessor.HttpContext.Session.Id);
                return loginStatus;
            }
            catch (Exception ex)
            {
                var errorObject = new { userName, password, isRemember, lockoutOnFailure };
                throw new ApplicationException(Messages.UserLoginFail);
            }
        }
        //public async Task<RegisterStatus> RegisterCustomer(User user, string password, string source = "", params string[] roleName)
        ////public async Task<RegisterStatus> RegisterCustomer(UserModel userModel, string password, params string[] roleName)
        //{
        //    try
        //    {
        //        var result = await _userManager.RegisterUser(user, password, roleName, null);
        //        if (result == RegisterStatus.Succeeded)
        //        {
        //            var newCustomer = new Customer()
        //            {
        //                Id = Guid.NewGuid(),
        //                UserId = user.Id,
        //                Source = source
        //            };
        //            await _unitOfWork.CustomerRepository.Add(newCustomer);
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("Register customer exception, user: {@user}, exception: {@ex}" + user + ex);
        //        throw new ApplicationException(Messages.CustomerRegisterFail);
        //    }

        //}
        public async Task<BaseResponse> RegisterAdminUser(NewUserViewModel model)
        {
            try
            {
                var userModel = new UserModel()
                {
                    FullName = model.FullName,
                    UserName = model.Email,
                    Email = model.Email,
                    Gender = model.Gender,
                    PhoneNumber = model.PhoneNumber,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    UserType = SysAdminType.Customer,
                    Address = "",
                    DOB = DateTime.ParseExact(model.DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture),
                    Active = true,
                    ParentId = model.ParentId,
                };

                var user = _mapper.Map<User>(userModel);
                var result = await _userManager.RegisterUser(user, model.Password, new string[] { model.Role }, userModel.ProductProviderId.HasValue ? new SysAdmin { Active = true, UserId = user.Id, ProductProviderId = userModel.ProductProviderId, Type = userModel.UserType } : null, model.ClassId, model.AcademicYear);
                if (result == RegisterStatus.Succeeded)
                    return BaseResponse.Ok("Tạo người dùng thành công", true);
                else if (result == RegisterStatus.ExistUser)
                {
                    return BaseResponse.Ok("Email đã tồn tại", false);
                }
                return BaseResponse.Ok("Tạo người dùng không thành công", false);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.AdminUserRegisterFail + ": {@model}, Ex: {@ex} " + model + ex);
                return null;
            }
        }


        public async Task<BaseResponse> CheckUserExist(CheckUserExistModel rq)
        {
            try
            {

                if (string.IsNullOrEmpty(rq.IdNumber) && string.IsNullOrEmpty(rq.Username))
                    return null;

                if (!string.IsNullOrEmpty(rq.IdNumber))
                {
                    var userByIdNumber = await _unitOfWork.UserRepository.Get(x => x.IdNumber == rq.IdNumber);
                    if (userByIdNumber == null)
                    {
                        if (!string.IsNullOrEmpty(rq.Username))
                        {
                            var userByUserName = await _unitOfWork.UserRepository.Get(x => x.UserName == rq.Username);
                            if (userByUserName == null)
                                return BaseResponse.Ok("Không tồn tại tài khoản với thông tin trên.", false);
                            else if (!userByUserName.Active) return BaseResponse.Ok("Không tồn tại tài khoản với thông tin trên.", false);
                            return BaseResponse.Ok("Tên đăng nhập đã tồn tại trên hệ thống, vui lòng thử lại.", true);
                        }
                        return BaseResponse.Ok("Không tồn tại tài khoản với thông tin trên.", false);
                    }
                    else if (!userByIdNumber.Active) return BaseResponse.Ok("Không tồn tại tài khoản với thông tin trên.", false);
                    return BaseResponse.Ok("Số CMND/CCCD đã có tài khoản, vui lòng đăng nhập", true);
                }
                else
                {
                    var userByUserName = await _unitOfWork.UserRepository.Get(x => x.UserName == rq.Username);
                    if (userByUserName == null)
                        return BaseResponse.Ok("Không tồn tại tài khoản với thông tin trên.", false);
                    else if (!userByUserName.Active) return BaseResponse.Ok("Không tồn tại tài khoản với thông tin trên.", false);
                    return BaseResponse.Ok("Tên đăng nhập đã tồn tại trên hệ thống, vui lòng thử lại.", true);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> IsUserInRoleAsync(UserModel userModel, string roleName, string roleNameSub = null)
        {
            try
            {
                var user = _mapper.Map<User>(userModel);
                if (roleNameSub == null)
                {
                    return await _userManager.IsInRole(user, roleName);
                }
                else
                {
                    var _starusRuleName = await _userManager.IsInRole(user, roleName);
                    var _starusRuleNameSub = await _userManager.IsInRole(user, roleNameSub);
                    return _starusRuleName || _starusRuleNameSub;
                }
            }
            catch (Exception ex)
            {
                var errorObject = new { userModel.UserType, userModel.Role, userModel.Phone, userModel.BirthDay, userModel.AvatarPath, userModel.FullName, roleName, roleNameSub };
                _logger.Error(Messages.UserInRoleCheckFail + "{@ex}" + ex);
                throw new ApplicationException(Messages.UserInRoleCheckFail);
            }
        }
        public async Task<BaseResponse> UpdateProfile(string userId, UserModelUpdate userModel)
        {
            try
            {
                var user = await _unitOfWork.UserRepository.Get(x => x.Id == userId);
                if (user == null)
                {
                    return BaseResponse.Ok(ErrorMessage.US26.GetDisplayName(), false);
                }
                user.DOB = DateTime.ParseExact(userModel.DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                user.FullName = userModel.FullName;
                user.Gender = userModel.Gender;
                user.PhoneNumber = userModel.PhoneNumber;
                user.ImageAvatarUrl = userModel.AvatarUrl;
                await _unitOfWork.UserRepository.Update(user);

                await _unitOfWork.SaveChange();
                return BaseResponse.Ok(ErrorMessage.US28.GetDisplayName(), true);
            }
            catch (Exception ex)
            {
                return BaseResponse.Ok(ErrorMessage.US27.GetDisplayName(), false);
            }
        }

        public async Task<BaseResponse> UpdateUser(UserModelUpdate userModel)
        {
            try
            {
                var user = await _unitOfWork.UserRepository.Get(x => x.Id == userModel.UserId);
                if (user == null)
                {
                    return BaseResponse.Ok(ErrorMessage.US26.GetDisplayName(), false);
                }
                user.DOB = DateTime.ParseExact(userModel.DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                user.FullName = userModel.FullName;
                user.Gender = userModel.Gender;
                user.PhoneNumber = userModel.PhoneNumber;
                user.ParentId = userModel.ParentId;
                await _unitOfWork.UserRepository.Update(user);
                var userRole = await _unitOfWork.UserRoleRepository.FindBy(x => x.UserId == userModel.UserId);
                await _unitOfWork.UserRoleRepository.BulkDelete(userRole);
                var userParent = await _unitOfWork.UserRepository.Get(x => x.Id == userModel.ParentId);
                await _unitOfWork.UserRoleRepository.Add(new UserRole
                {
                    UserId = userModel.UserId,
                    RoleId = (await _unitOfWork.RoleRepository.Get(x => x.Name == userModel.Role)).Id
                });
                if (userModel.Role == RoleName.Student)
                {
                    if (userModel.ClassList != null && userModel.ClassList.Count > 0)
                    {
                        // logic xử lý kích phụ huynh ra khỏi các nhóm chat của lớp cũ trước khi sửa và add vào nhóm mới sau khi sửa
                        var currentAcademicYear = StringHelper.GetCurrentAcademicYear(); // Lấy năm hiện tại
                        var classByCurrentAcademicYear = userModel.ClassList.FirstOrDefault(x => x.AcademicYear == currentAcademicYear); // lấy dữ liệu lớp năm hiện tại trong list dữ liệu FE đẩy lên

                        var classNew = await _unitOfWork.ClassRepository.Get(x => x.Id == classByCurrentAcademicYear.ClassId); // lấy thông tin lớp sửa
                        var userTeacherNew = await _unitOfWork.UserRepository.Get(x => x.Id == classNew.HomeRoomTeacherId); // lấy thông tin gv chủ nhiệm của lớp mới để add nhóm
                        var chatGroupClassNew = await _unitOfWork.ChatGroupRepository.Get(x => x.ClassName == classNew.Name); // lấy thông tin nhóm chung của lớp mới
                        var chatGroupClassNewWithTeacher = await _unitOfWork.ChatGroupRepository.Add(new ChatGroup
                        {
                            Name = userTeacherNew.FullName + ", " + userParent.FullName + "-" + currentAcademicYear,
                            //AcademicYear = currentAcademicYear,
                        }); // Thêm mới group giữa phụ huynh và giáo viên chủ nhiệm mới
                        var chatGroupUserOld = (await _unitOfWork.ChatGroupUserRepository.FindBy(x => x.UserId == userModel.ParentId)).ToList(); // Lấy group hiện tại đang join
                        await _unitOfWork.ChatGroupUserRepository.BulkDelete(chatGroupUserOld); // Kích phụ huynh của học sinh ra khỏi các nhóm chat hiện tại

                        await _unitOfWork.ChatGroupUserRepository.BulkInsert(new List<ChatGroupUser>
                        {
                            new ChatGroupUser
                            {
                                UserId = userModel.ParentId,
                                GroupId = chatGroupClassNew.Id,
                            }, // thêm phụ huynh vào nhóm lớp mới
                             new ChatGroupUser
                            {
                                UserId = userModel.ParentId,
                                GroupId = chatGroupClassNewWithTeacher.Id,
                            }, // thêm phụ huynh vào nhóm riêng với giáo viên chủ nhiệm mới
                             new ChatGroupUser
                            {
                                UserId = classNew.HomeRoomTeacherId,
                                GroupId = chatGroupClassNewWithTeacher.Id,
                            } // thêm giáo viên chủ nhiệm vào nhóm riêng với giáo viên chủ nhiệm mới
                        });


                        //logic kích học sinh khỏi lớp cũ và thêm vào lớp mới
                        var classOld = await _unitOfWork.StudentClassRepository.Get(x => x.StudentId == userModel.UserId && x.AcademicYear == currentAcademicYear);
                        var studentClassList = (await _unitOfWork.StudentClassRepository.FindBy(x => x.StudentId == userModel.UserId && x.AcademicYear == currentAcademicYear)).ToList();
                        await _unitOfWork.StudentClassRepository.BulkDelete(studentClassList);
                        await _unitOfWork.StudentClassRepository.BulkInsert(userModel.ClassList.Select(x => new StudentClass
                        {
                            ClassId = x.ClassId,
                            StudentId = userModel.UserId,
                            AcademicYear = x.AcademicYear
                        }).ToList());

                    }
                }


                await _unitOfWork.SaveChange();
                return BaseResponse.Ok(ErrorMessage.US28.GetDisplayName(), true);
            }
            catch (Exception ex)
            {
                return BaseResponse.Ok(ErrorMessage.US27.GetDisplayName(), false);
            }

        }

        public async Task<BaseResponse> ResetPassword(ResetPasswordViewModel model)
        {
            try
            {
                var user = new User();
                user = await _unitOfWork.UserRepository.Get(x => x.UserName == model.UserName);
                if (user == null)
                {
                    return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);
                }
                var mailConfig = new MailConfig()
                {
                    EmailFrom = _configuration.GetValue<string>("EmailConfig:EmailFrom"),
                    EnableSsl = _configuration.GetValue<bool>("EmailConfig:EnableSsl"),
                    Port = _configuration.GetValue<int>("EmailConfig:Port"),
                    Host = _configuration.GetValue<string>("EmailConfig:Host"),
                    Username = _configuration.GetValue<string>("EmailConfig:Username"),
                    Password = _configuration.GetValue<string>("EmailConfig:Password"),
                    EmailSenderName = _configuration.GetValue<string>("EmailConfig:EmailSenderName"),
                    EmailSubject = "",
                };
                if (string.IsNullOrEmpty(model.OTP))
                {

                    var otp = StringHelper.RandomNumber(6);
                    // add OTP vào DB trước khi gửi mail cho người dùng
                    var otpTransaction = new OTPTransaction
                    {
                        PhoneNumber = user.UserName,
                        OTPCode = otp,
                        Type = OTPType.ForgotPassword,
                        EffectiveDate = System.DateTime.Now,
                        ExpiredDate = System.DateTime.Now.AddMinutes(10),
                        OTPCheckCount = 0,
                        IsUsed = false
                    };
                    await _unitOfWork.OTPTransactionRepository.Add(otpTransaction);
                    mailConfig.EmailSubject = "Mã xác thực đặt lại mật khẩu";
                    mailConfig.MailTo = user.UserName;
                    mailConfig.EmailBody = $"<p>Mã xác thực của bạn là : {otp}<p>";
                    _emailSender.SendEmail(mailConfig);
                    return BaseResponse.Ok(ErrorMessage.OTP00.GetDisplayName(), true);
                }
                else
                {
                    var otpTransaction = await _unitOfWork.OTPTransactionRepository.Get(x => x.PhoneNumber == model.UserName && x.ExpiredDate >= System.DateTime.Now && x.IsUsed == false);
                    if (otpTransaction == null)
                    {
                        return BaseResponse.Ok(ErrorMessage.OTP03.GetDisplayName(), false);
                    }
                    var password = PasswordGenerator.GeneratePassword(true, true, true, true, false, 8);
                    var passwordHash = _appUserManager.PasswordHasher.HashPassword(user, password);
                    user.PasswordHash = passwordHash;
                    await _unitOfWork.UserRepository.Update(user);
                    await _unitOfWork.SaveChange();
                    mailConfig.MailTo = user.UserName;
                    mailConfig.EmailSubject = "Cấp lại mật khẩu mới";
                    mailConfig.EmailBody = $"<p>Mật khẩu mới của bạn là: {password}<p>";
                    _emailSender.SendEmail(mailConfig);
                    return BaseResponse.Ok(ErrorMessage.PW02.GetDisplayName(), true);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.UserResetPasswordFail + "{@errorObject}, {@ex}" + ex);
                return null;
            }
        }

        public bool IsSignedIn(ClaimsPrincipal user, bool isClient)
        {
            try
            {
                return _userManager.IsSignedIn(user, isClient);
            }
            catch (Exception ex)
            {
                var errorObject = new { user.Identity.Name, isClient };
                _logger.Error(Messages.UserSigninCheckFail + "{@ex}" + ex);
                throw new ApplicationException(Messages.UserSigninCheckFail);
            }
        }

        public async Task<BaseResponse> ChangePassword(ChangePasswordViewModel rq)
        {
            try
            {
                _logger.Information("test change password: {@rq}" + rq);
                var currentUser = await _unitOfWork.CurrrentUser();
                if (currentUser == null || !string.IsNullOrEmpty(currentUser.PhoneNumber) && currentUser.PhoneNumber != rq.PhoneNumber || rq.ConfirmPassword != rq.NewPassword || string.IsNullOrEmpty(rq.UserName))
                    return BaseResponse.Ok("Cập nhật thông tin tài khoản thất bại.", false);
                if (currentUser.UserName != currentUser.UserName.ToMBDefaultUserName() && string.IsNullOrEmpty(rq.OldPassword))
                    return BaseResponse.Ok(new { Code = ErrorMessage.PW05.ToString() }, false, ErrorMessage.PW05.GetDisplayName());
                if (currentUser.UserName != currentUser.UserName.ToMBDefaultUserName() && !string.IsNullOrEmpty(rq.OldPassword) && !await _appUserManager.CheckPasswordAsync(currentUser, rq.OldPassword))
                    return BaseResponse.Ok(new { Code = ErrorMessage.PW05.ToString() }, false, ErrorMessage.PW05.GetDisplayName());

                if (currentUser.UserName == currentUser.UserName.ToMBDefaultUserName())
                {
                    var userByUserName = await _unitOfWork.UserRepository.Get(x => x.UserName == rq.UserName);
                    if (userByUserName != null)
                        return BaseResponse.Ok("Tên đăng nhập đã tồn tại trên hệ thống, vui lòng thử lại.", false);
                    currentUser.UserName = rq.UserName;
                    currentUser.NormalizedUserName = rq.UserName;
                }
                if (string.IsNullOrEmpty(currentUser.PhoneNumber))
                {
                    currentUser.PhoneNumber = rq.PhoneNumber;
                }
                else if (currentUser.UserName != rq.UserName)
                    return BaseResponse.Ok("Tên đăng nhập đã tồn tại trên hệ thống, vui lòng thử lại.", false);

                if (!rq.NewPassword.CheckBadPassword())
                    return BaseResponse.Ok("Vui lòng không đặt mật khẩu quá đơn giản.", false);

                currentUser.PasswordHash = _appUserManager.PasswordHasher.HashPassword(currentUser, rq.NewPassword);
                currentUser.Active = true;
                await _unitOfWork.UserRepository.Update(currentUser);
                await _unitOfWork.SaveChange();
                return BaseResponse.Ok("Cập nhật thông tin tài khoản thành công", true);
            }
            catch (Exception ex)
            {
                _logger.Error("update user password failed, ex: {@ex}" + ex);
                return null;
            }
        }

        public async Task<IEnumerable<UserModel>> GetUsersByRoleAsync(string role)
        {
            try
            {
                var users = await _appUserManager.GetUsersInRoleAsync(role);
                return _mapper.Map<IEnumerable<User>, IEnumerable<UserModel>>(users);
            }
            catch (Exception ex)
            {
                var errorObject = new { role };
                _logger.Error(Messages.UserGetFail + "{@ex}" + ex);
                throw new ApplicationException(Messages.UserGetFail);
            }
        }

        public async Task<PagingResultDto<UserAdminDto>> GetAllAdminUsers(string keyword, int pageIndex, int pageSize)
        {
            try
            {
                //TO DO: Need re-factor code
                var users = await _userManager.GetAllUserByRoles(RoleName.Admin);
                var userModels = users.OrderByDescending(x => x.Active).ThenByDescending(x => x.CreatedDate).Select(h => _mapper.Map<UserModel>(h)).ToList();
                foreach (var user in userModels)
                {
                    user.Roles = (await _userManager.GetRoleUser(user)).Where(x => !x.Contains(RoleName.SystemAdmin) && !x.Contains(RoleName.Admin)).ToList();
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim().ToLower();
                    userModels = userModels.Where(x => !x.IsDeleted && (x.Roles != null && x.Roles.Any(y => y.ToLower().Contains(keyword))
                                                      || x.FullName != null && x.FullName.ToLower().Contains(keyword)
                                                      || x.Company != null && x.Company.ToLower().Contains(keyword)
                                                      || x.Email != null && x.Email.ToLower().Contains(keyword)
                                                       )).ToList();
                }


                return new PagingResultDto<UserAdminDto>(userModels.Count(), _mapper.Map<List<UserAdminDto>>(userModels.Skip((pageIndex - 1) * pageSize).Take(pageSize)).ToList());
            }
            catch (Exception ex)
            {
                var errorObject = new { keyword };
                _logger.Error(Messages.AdminUserGetFail + "{@ex}" + ex);
                return null;
            }
        }

        public async Task<PagingResultDto<UserAdminDto>> GetAllUsers(string role, int? classId, string keyword, int pageIndex, int pageSize)
        {
            try
            {

                var users = await _unitOfWork.UserRepository.GetAll();
                if (classId != null)
                {
                    if (role == RoleName.Student)
                    {
                        var userIdByClass = (await _unitOfWork.StudentClassRepository.FindBy(x => x.ClassId == classId && !x.IsDeleted)).Select(x => x.StudentId);
                        users = users.Where(x => userIdByClass.Contains(x.Id));
                    }
                    if (role == RoleName.Teacher)
                    {
                        var classById = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                        users = users.Where(x => x.Id == classById.HomeRoomTeacherId);
                    }
                }
                if (!string.IsNullOrEmpty(role))
                {
                    var userByRole = (await _unitOfWork.UserRoleRepository.FindBy(x => x.Role.Name == role)).Select(x => x.UserId);
                    users = users.Where(x => userByRole.Contains(x.Id));
                }
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = keyword.Trim().ToLower();
                    users = users.Where(x => !x.IsDeleted
                                                      && x.FullName != null && x.Email != null && (x.FullName.ToLower().Contains(keyword) || x.Email.ToLower().Contains(keyword))
                                                       );
                }
                var userModels = users.OrderByDescending(x => x.Active).ThenByDescending(x => x.CreatedDate).Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<UserModel>(h)).ToList();
                foreach (var user in userModels)
                {
                    user.Roles = (await _userManager.GetRoleUser(user)).Where(x => !x.Contains(RoleName.SystemAdmin)).ToList();
                }

                return new PagingResultDto<UserAdminDto>(userModels.Count(), _mapper.Map<List<UserAdminDto>>(userModels).ToList());
            }
            catch (Exception ex)
            {
                var errorObject = new { keyword };
                _logger.Error(Messages.AdminUserGetFail + "{@ex}" + ex);
                return null;
            }
        }

        public async Task<BaseResponseNew<List<UserAdminDto>>> GetAllParent()
        {
            try
            {
                var userList = await _userManager.GetAllUserByRoles(RoleName.Parent);
                userList = userList.Where(x => x.Active).ToList();
                return BaseResponseNew<List<UserAdminDto>>.Success(_mapper.Map<List<UserAdminDto>>(userList.ToList()));
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BaseResponseNew<List<UserAdminDto>>> GetParentByStudentClass(string userId, List<string> roles)
        {
            try
            {
                var currentAcademicYear = StringHelper.GetCurrentAcademicYear();
                var parentByStudentClassQuery = await _unitOfWork.StudentClassRepository.FindBy(x => x.AcademicYear == currentAcademicYear, "Student");
                if (roles.Contains(RoleName.Teacher))
                {
                    var classByTeacher = await _unitOfWork.ClassRepository.Get(x => x.HomeRoomTeacherId == userId);
                    parentByStudentClassQuery = parentByStudentClassQuery.Where(x => x.ClassId == classByTeacher.Id);
                }
                var parentByStudentClass = parentByStudentClassQuery.Select(x => x.Student.ParentId).ToList();
                var userList = await _userManager.GetAllUserByRoles(RoleName.Parent);
                userList = userList.Where(x => x.Active && parentByStudentClass.Contains(x.Id)).ToList();
                return BaseResponseNew<List<UserAdminDto>>.Success(_mapper.Map<List<UserAdminDto>>(userList.ToList()));
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<BaseResponseNew<List<UserAdminDto>>> GetAllTeacher()
        {
            try
            {
                var userList = await _userManager.GetAllUserByRoles(RoleName.Teacher);
                userList = userList.Where(x => x.Active).ToList();
                return BaseResponseNew<List<UserAdminDto>>.Success(_mapper.Map<List<UserAdminDto>>(userList.ToList()));
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BaseResponseNew<List<UserAdminDto>>> GetStudentByClass(int classId)
        {
            try
            {
                var userList =
                    (await _unitOfWork.StudentClassRepository.FindBy(x => x.ClassId == classId, "Student")).Select(x => x.Student).ToList();
                userList = userList.Where(x => x.Active).ToList();
                return BaseResponseNew<List<UserAdminDto>>.Success(_mapper.Map<List<UserAdminDto>>(userList.ToList()));
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<BaseResponseNew<UserDetailModel>> GetDetailUser(string userId)
        {
            try
            {
                var user = await _userManager.GetUserById(userId);
                if (user == null)
                {
                    return null;
                }
                var resp = new UserDetailModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Dob = user.DOB.ToString("dd/MM/yyyy"),
                    Gender = user.GenderString,

                    Roles = user.UserRoles.Select(x => x.Role.Name).ToList(),
                    ClassList = (await _unitOfWork.StudentClassRepository.FindBy(x => x.StudentId == user.Id && !x.IsDeleted, "Class")).Select(x => new ClassRespModel
                    {
                        ClassName = x.Class.Name,
                        AcademicYear = x.AcademicYear,
                        ClassId = x.ClassId
                    }).ToList(),
                    ParentId = user.ParentId
                };
                return BaseResponseNew<UserDetailModel>.Success(resp);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<UserModel> GetCurrentUser()
        {
            try
            {
                var user = await _userManager.GetCurrentUser();
                if (user == null)
                    return null;
                var userModel = _mapper.Map<UserModel>(user);

                var roles = (await _unitOfWork.UserRoleRepository.FindBy(x => x.UserId == user.Id)).Where(x => x.Role.Active).Select(x => x.Role.Name).ToList();
                //var roles = await _userManager.GetRoleUser(user);
                userModel.Roles = roles;
                if (roles != null && roles.Count() > 0)
                {
                    userModel.Claims = new List<string>();
                    foreach (var item in roles)
                    {
                        var claims = await _roleManager.GetClaimsByRoleName(item);
                        if (claims.Any())
                        {
                            claims.ToList().ForEach(i =>
                            {
                                userModel.Claims.Add(i.Value);
                            });
                        }
                    }
                }


                return userModel;
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.UserGetFail + "{@ex}" + ex);
                return null;
            }
        }


        public async Task UpdateSecurityStamp(string userName)
        {
            try
            {
                await _userManager.UpdateSecurityStamp(userName);
            }
            catch (Exception ex)
            {
                var errorObject = new { userName };
                _logger.Error(Messages.SecurityStampUpdateFail + "{@ex}" + ex);
                throw new ApplicationException(Messages.SecurityStampUpdateFail);
            }
        }

        public async Task<bool> IsInClaimAuthAsync(string claimName, string username)
        {
            try
            {
                var claimNames = claimName.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                var user = await _userManager.GetUserByNameRepo(username);
                var listRoles = await _userManager.GetRoleUser(user);
                foreach (var item in listRoles)
                {
                    var role = await _roleManager.GetByNameAsync(item);
                    if (role.Active)
                    {
                        var hasClaim = await _roleManager.GetClaimsByRoleAsync(role);
                        if (hasClaim.Any(c => c.Type == ClaimTypesCustom.Permission && claimNames.Contains(c.Value)))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                var errorObject = new { claimName, username };
                _logger.Error(Messages.ClaimAuthGetFail + "{@ex}" + ex);
                throw new ApplicationException(Messages.ClaimAuthGetFail);
            }

        }

        public async Task<List<string>> GetCurentUserRoleName()
        {
            try
            {
                var currentUser = await _userManager.GetCurrentUser();
                var roleNames = await _userManager.GetRoleUser(currentUser);
                return roleNames;
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.RoleNameGetFail + "{@ex}" + ex);
                return null;
            }
        }

        public async Task<BaseResponse> ChangeStatus(ActiveStringModel model)
        {
            try
            {
                var user = await _unitOfWork.UserRepository.Get(x => x.Id == model.Id);
                if (user != null)
                {
                    user.Active = !user.Active;
                    await _unitOfWork.UserRepository.Update(user);
                    await _unitOfWork.SaveChange();
                    return BaseResponse.Ok("Cập nhật trạng thái thành công", true);
                }
                return BaseResponse.Ok(Messages.UserChangeStatusFail, false);
            }
            catch (Exception ex)
            {
                var errorObject = new { model.Username, model.Active };
                _logger.Error(Messages.UserChangeStatusFail + "{@errorObject}, {@ex}" + errorObject + ex);
                return null;
            }
        }

        public async Task<BaseResponse> Disable2FA(string id)
        {
            try
            {
                var user = await _userManager.GetUserById(id);
                if (user == null)
                    return BaseResponse.Ok(ErrorMessage.US26.GetDisplayName(), false);
                if (!user.TwoFactorEnabled)
                    return BaseResponse.Ok("Đã tắt xác thực cho người dùng này", false);
                var disable2faResult = await SetTwoFactorEnabledAsync(user.UserName, false);
                if (disable2faResult.Succeeded)
                    return BaseResponse.Ok("Tắt xác thực thành công", true);
                return BaseResponse.Ok("Tắt xác thực thất bại", false);
            }
            catch (Exception ex)
            {
                _logger.Error("Lỗi khi tắt 2FA user: {@id}, {ex}: }" + id + ex);
                return null;
            }
        }





        public async Task<SysAdminModel> GetSysAdminCurrentUser()
        {
            var currentUser = await _userManager.GetCurrentUser();
            if (currentUser == null)
                throw new Exception(Messages.UserNotLogin);

            var sysAdmin = await _unitOfWork.SysAdminRepository.Get(x => x.UserId == currentUser.Id, "ProductProvider");

            //if (sysAdmin?.ProductProviderId == null) throw new Exception(Messages.ProviderNotFound);
            return _mapper.Map<SysAdminModel>(sysAdmin);
        }

        public async Task<SysAdminModel> GetSysAdminCurrentUserForCskh()
        {
            var currentUser = await _userManager.GetCurrentUser();
            if (currentUser == null)
                throw new Exception(Messages.UserNotLogin);

            var sysAdmin = await _unitOfWork.SysAdminRepository.Get(x => x.UserId == currentUser.Id, "ProductProvider");
            if (sysAdmin?.ProductProviderId == null) return null;
            return _mapper.Map<SysAdminModel>(sysAdmin);
        }



        public async Task<BaseResponseNew<AuthenticationResponse>> AuthenticateAsync(ApiLoginModel rq, string ipAddress, HttpContext httpContext)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            //_logger.Information("Request login: {@rq}", rq);
            var response = new AuthenticationResponse();
            try
            {
                var userName = rq.UserName;
                var user = new User();

                user = await _userManager.GetUserByName(userName);
                if (user != null && !user.IsCancelled && !user.IsDeleted && user.Active)
                {
                    var result = await _userManager.CheckPasswordAsync(user, rq.Password);
                    if (!result)
                    {
                        user.AccessFailedCount++;
                        await _userManager.UpdateUser(user);
                        response.RequestCount = user.AccessFailedCount;
                        return BaseResponseNew<AuthenticationResponse>.ErrorMessage(response, ErrorMessage.LG06.GetDisplayName());
                    }
                }
                else if (user != null && !user.IsDeleted && user.Active)
                {
                    return BaseResponseNew<AuthenticationResponse>.ErrorMessage(response, ErrorMessage.LG06.GetDisplayName());
                }
                else
                {
                    return BaseResponseNew<AuthenticationResponse>.ErrorMessage(response, ErrorMessage.LG06.GetDisplayName());
                }
                var deviceCookie = httpContext.GetCookie(Cookies.Device);
                var environment = System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (!string.IsNullOrEmpty(deviceCookie))
                {
                    var tokenVerify = CookieHelper.GenerateDeviceCookie(user.Id, userName, ipAddress);

                }
                else
                {

                }
                var tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtSecurityToken = await _userManager.GenerateJWToken(user, null);
                response = new AuthenticationResponse()
                {
                    Id = user.Id,
                    JWToken = tokenHandler.WriteToken(jwtSecurityToken),
                    FullName = user.FullName,
                    ExpiredAt = jwtSecurityToken.ValidTo.ToString("o"),
                    UserName = user.UserName == user.UserName.ToMBDefaultUserName() ? "" : user.UserName,
                    DOB = user.DOB == DateTime.MinValue ? "" : user.DOB.ToString("yyyy-MM-dd"),
                    Gender = user.Gender.ToString(),
                    PhoneNumber = user.PhoneNumber,
                    FirstLogin = user.LastLogin == DateTime.MinValue,
                    ImageAvatarUrl = user.ImageAvatarUrl,
                    Roles = (await _appUserManager.GetRolesAsync(user)).ToList(),
                    CurrentAcademicYear = StringHelper.GetCurrentAcademicYear(),
                };
                var classByTeacher = await _unitOfWork.ClassRepository.Get(x => x.HomeRoomTeacherId == user.Id);
                if (classByTeacher != null)
                {
                    response.ClassId = classByTeacher.Id;
                }
                //_logger.Information("Generate token thành công sau: {@time} ms", stopwatch.ElapsedMilliseconds);
                var refresh = await _unitOfWork.RefreshTokenRepository.Get(x => x.Expires < DateTime.Now && x.UserId == user.Id);

                if (refresh != null)
                {
                    refresh.Token = _userManager.GenerateRefreshToken();
                    refresh.Expires = _userManager.GenerateRefreshTokenExpireTime();
                    refresh.Revoked = null;
                    refresh.Created = DateTime.Now;
                    await _unitOfWork.RefreshTokenRepository.Update(refresh);
                }
                else
                {
                    refresh = new RefreshToken()
                    {
                        Token = _userManager.GenerateRefreshToken(),
                        Expires = _userManager.GenerateRefreshTokenExpireTime(),
                        Created = DateTime.Now,
                        CreatedByIp = ipAddress,
                        UserId = user.Id
                    };
                    await _unitOfWork.RefreshTokenRepository.Add(refresh);
                }
                //_logger.Information("Generate refresh token thành công sau: {@time} ms", stopwatch.ElapsedMilliseconds);

                user.LastLoginIpAddress = ipAddress;
                user.LastLogin = DateTime.Now;
                response.RefreshToken = refresh.Token;
                await _unitOfWork.UserRepository.Update(user);
                await _unitOfWork.SaveChange();
                //_logger.Information("Cập nhật user sau login thành công sau: {@time} ms", stopwatch.ElapsedMilliseconds);
                //_logger.Information("Lấy dữ liệu deeplink thành công sau: {@time} ms", stopwatch.ElapsedMilliseconds);
                httpContext.SetCookie(CookieAuthenticationDefaults.AuthenticationScheme, response.JWToken);
                stopwatch.Stop();
                //_logger.Information("Login success: total time {@time} ms, {@response}", stopwatch.ElapsedMilliseconds, response.UserName);
                return BaseResponseNew<AuthenticationResponse>.Success(response);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.Error("Đăng nhập thất bại, ex: {@ex}" + ex);
                return BaseResponseNew<AuthenticationResponse>.ErrorMessage(response, ErrorMessage.LG01.GetDisplayName());
            }
        }



        public async Task<BaseResponseNew<AuthenticationResponse>> RefreshToken(string token, string ipAddress, HttpContext httpContext)
        {
            try
            {
                _logger.Error("refresh token input: " + token);
                var user = await _userManager.GetUserByRefreshToken(token);

                // return null if no user found with token or token is no longer active
                if (user == null) return null;
                //_cachingService.ClearEntry(string.Format(CachingEntityName.User_AccessToken, user.Id, token));
                var refreshToken = user.RefreshTokens.FirstOrDefault(x => x.Token == token);
                if (!refreshToken.IsActive) return null;
                refreshToken.Token = _userManager.GenerateRefreshToken();
                refreshToken.Expires = _userManager.GenerateRefreshTokenExpireTime();
                //_logger.Information("Refresh token for user: {@username}", user.UserName);
                user.LastLogin = DateTime.Now;
                await _unitOfWork.RefreshTokenRepository.Update(refreshToken);
                await _userManager.UpdateUser(user);
                await _unitOfWork.SaveChange();

                // generate new jwt
                var jwtSecurityToken = await _userManager.GenerateJWToken(user, null, true);

                AuthenticationResponse response = new AuthenticationResponse();
                response.Id = user.Id;
                response.JWToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
                response.FullName = user.FullName;
                response.IsVerified = user.PhoneNumberConfirmed;
                response.ExpiredAt = jwtSecurityToken.ValidTo.ToString("o");
                response.RefreshToken = refreshToken.Token;
                response.PhoneNumber = user.PhoneNumber;
                response.ImageAvatarUrl = $"{_baseFileUrl}/userdefault/{user.GenderString}/avatar.png";

                //var cacheToken = _cachingService.GetEntry<List<UserTokenModel>>(string.Format(CachingEntityName.User_AccessToken, user.Id));
                //var tokenAddCache = new UserTokenModel() { Token = response.JWToken, RefrestToken = refreshToken.Token, Expires = jwtSecurityToken.ValidTo };

                //if (cacheToken != null)
                //	cacheToken.Add(tokenAddCache);
                //else
                //	cacheToken = new List<UserTokenModel>() { tokenAddCache };
                //_cachingService.AddEntry(string.Format(CachingEntityName.User_AccessToken, user.Id), cacheToken);

                httpContext.SetCookie(CookieAuthenticationDefaults.AuthenticationScheme, response.JWToken);
                httpContext.SetCookie("RefreshToken", refreshToken.Token);

                _logger.Error("Refresh token response: " + response.JWToken + " new refresh token:" + response.RefreshToken);
                return BaseResponseNew<AuthenticationResponse>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.Error("refresh token failed " + ex.StackTrace);
                return null;
            }
        }

        private static ExcelPackage OpenExcelPackageSafe(MemoryStream original)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            try
            {
                original.Position = 0;
                var p = new ExcelPackage(original);
                _ = p.Workbook.Worksheets.Count;
                return p;
            }
            catch (NullReferenceException ex) when (ex.Message.Contains("dataValidation", StringComparison.OrdinalIgnoreCase)
                                                || ex.Message.Contains("formula1", StringComparison.OrdinalIgnoreCase))
            {

                var fixedMs = FixInvalidDataValidationsInXlsx(original);
                var p2 = new ExcelPackage(fixedMs);
                _ = p2.Workbook.Worksheets.Count;
                return p2;
            }
        }
        private static MemoryStream FixInvalidDataValidationsInXlsx(Stream input)
    {
        var ms = new MemoryStream();
        input.Position = 0;
        input.CopyTo(ms);
        ms.Position = 0;

        using (var zip = new ZipArchive(ms, ZipArchiveMode.Update, leaveOpen: true))
        {
            var sheetEntryNames = zip.Entries
                .Where(e => e.FullName.StartsWith("xl/worksheets/", StringComparison.OrdinalIgnoreCase)
                         && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                .Select(e => e.FullName)
                .ToList();

            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

            foreach (var entryName in sheetEntryNames)
            {
                var entry = zip.GetEntry(entryName);
                if (entry == null) continue;

                XDocument doc;
                using (var s = entry.Open())
                    doc = XDocument.Load(s);

                var dvs = doc.Descendants(ns + "dataValidation").ToList();
                int removed = 0;

                foreach (var dv in dvs)
                {
                    // EPPlus crash khi dataValidation không có formula1
                    if (!dv.Elements(ns + "formula1").Any())
                    {
                        dv.Remove();
                        removed++;
                    }
                }

                if (removed == 0) continue;

                var dataValidations = doc.Descendants(ns + "dataValidations").FirstOrDefault();
                if (dataValidations != null)
                {
                    var count = dataValidations.Elements(ns + "dataValidation").Count();
                    if (count == 0) dataValidations.Remove();
                    else dataValidations.SetAttributeValue("count", count);
                }

                // ghi đè entry
                entry.Delete();
                var newEntry = zip.CreateEntry(entryName);
                using var ws = newEntry.Open();
                doc.Save(ws);
            }
        }

        ms.Position = 0;
        return ms;
    }

        private async Task EnsureUserRoleAsync(string userId, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName)) return;

            var role = await _unitOfWork.RoleRepository.Get(r => r.Name == roleName);
            if (role == null) return;

            var existed = await _unitOfWork.UserRoleRepository.Get(ur => ur.UserId == userId && ur.RoleId == role.Id);
            if (existed == null)
            {
                await _unitOfWork.UserRoleRepository.Add(new UserRole
                {
                    UserId = userId,
                    RoleId = role.Id
                });
            }
        }

        private async Task EnsureTeacherInClassGroupAsync(string teacherId, Class classEntity)
        {
            if (string.IsNullOrWhiteSpace(teacherId) || classEntity == null) return;

            var classGroup = await _unitOfWork.ChatGroupRepository.Get(g =>
                g.ClassName == classEntity.Name || g.Name == classEntity.Name
            );

            if (classGroup == null)
            {
                classGroup = await _unitOfWork.ChatGroupRepository.Add(new ChatGroup
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    Name = classEntity.Name,
                    ClassName = classEntity.Name
                });
            }

            var exist = await _unitOfWork.ChatGroupUserRepository.Get(x => x.UserId == teacherId && x.GroupId == classGroup.Id);
            if (exist == null)
            {
                await _unitOfWork.ChatGroupUserRepository.Add(new ChatGroupUser
                {
                    UserId = teacherId,
                    GroupId = classGroup.Id
                });
            }
        }

        private async Task EnsureParentChatGroupsAsync(string parentId, Class classEntity, string academicYear)
        {
            if (string.IsNullOrWhiteSpace(parentId) || classEntity == null) return;

            if (string.IsNullOrWhiteSpace(academicYear))
                academicYear = StringHelper.GetCurrentAcademicYear();

            var parent = await _unitOfWork.UserRepository.Get(x => x.Id == parentId && !x.IsDeleted);
            if (parent == null) return;

            if (string.IsNullOrWhiteSpace(classEntity.HomeRoomTeacherId)) return;
            var teacher = await _unitOfWork.UserRepository.Get(x => x.Id == classEntity.HomeRoomTeacherId && !x.IsDeleted);
            if (teacher == null) return;

            var classGroup = await _unitOfWork.ChatGroupRepository.Get(g =>
                g.ClassName == classEntity.Name || g.Name == classEntity.Name
            );

            if (classGroup == null)
            {
                classGroup = await _unitOfWork.ChatGroupRepository.Add(new ChatGroup
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    Name = classEntity.Name,
                    ClassName = classEntity.Name,
                });
            }

            var privateGroupName = $"{teacher.FullName}, {parent.FullName}-{academicYear}";
            var privateGroup = await _unitOfWork.ChatGroupRepository.Get(g => g.Name == privateGroupName);

            if (privateGroup == null)
            {
                privateGroup = await _unitOfWork.ChatGroupRepository.Add(new ChatGroup
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    Name = privateGroupName
                });
            }

            var groupIds = new List<Guid> { classGroup.Id, privateGroup.Id };
            var userIds = new List<string> { parentId, teacher.Id };

            var existing = (await _unitOfWork.ChatGroupUserRepository.FindBy(x =>
                groupIds.Contains(x.GroupId) && userIds.Contains(x.UserId)
            )).ToList();

            bool Has(string userId, Guid groupId) => existing.Any(m => m.UserId == userId && m.GroupId == groupId);

            var toInsert = new List<ChatGroupUser>();

            if (!Has(parentId, classGroup.Id))
                toInsert.Add(new ChatGroupUser { UserId = parentId, GroupId = classGroup.Id });

            if (!Has(parentId, privateGroup.Id))
                toInsert.Add(new ChatGroupUser { UserId = parentId, GroupId = privateGroup.Id });

            if (!Has(teacher.Id, privateGroup.Id))
                toInsert.Add(new ChatGroupUser { UserId = teacher.Id, GroupId = privateGroup.Id });

            if (!Has(teacher.Id, classGroup.Id))
                toInsert.Add(new ChatGroupUser { UserId = teacher.Id, GroupId = classGroup.Id });

            if (toInsert.Count > 0)
                await _unitOfWork.ChatGroupUserRepository.BulkInsert(toInsert);
        }

        private async Task EnsurePrivateGroupsForAllParentsInClassAsync(Class classEntity, string academicYear)
        {
            if (classEntity == null) return;

            if (string.IsNullOrWhiteSpace(academicYear))
                academicYear = StringHelper.GetCurrentAcademicYear();

            var sc = (await _unitOfWork.StudentClassRepository
                .FindBy(x => x.ClassId == classEntity.Id && x.AcademicYear == academicYear, "Student"))
                .Where(x => x.Student != null && !string.IsNullOrWhiteSpace(x.Student.ParentId))
                .ToList();

            var parentIds = sc.Select(x => x.Student.ParentId).Distinct().ToList();

            foreach (var pid in parentIds)
                await EnsureParentChatGroupsAsync(pid, classEntity, academicYear);
        }


        public async Task<BaseResponse> ImportUsersFromExcel_EPPlus(IFormFile file, string defaultPassword, bool dryRun)
        {
            var errors = new List<object>();

            int createdParents = 0, updatedParents = 0;
            int createdStudents = 0, updatedStudents = 0;
            int createdTeachers = 0, updatedTeachers = 0;
            int skipped = 0;

            var parentEmailToId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                ms.Position = 0;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = OpenExcelPackageSafe(ms);

                var wsParents = package.Workbook.Worksheets["Parents"];
                var wsStudents = package.Workbook.Worksheets["Students"];
                var wsTeachers = package.Workbook.Worksheets["Teachers"]; // optional

                if (wsParents == null || wsStudents == null)
                    return BaseResponse.Ok("Thiếu sheet Parents hoặc Students.", false);

                // =========================================================
                // 1) IMPORT / UPSERT PARENTS
                // =========================================================
                var parentLastRow = wsParents.Dimension?.End.Row ?? 0;
                for (int row = 3; row <= parentLastRow; row++)
                {
                    var fullName = GetText(wsParents, row, 1);
                    var email = GetText(wsParents, row, 2);
                    var gender = ParseGender(GetText(wsParents, row, 3));
                    var dob = ReadDate(wsParents, row, 4);
                    var phone = GetText(wsParents, row, 5);
                    var address = GetText(wsParents, row, 6);
                    var idNumber = GetText(wsParents, row, 7);

                    if (string.IsNullOrWhiteSpace(email)) break;

                    var existParent = await _unitOfWork.UserRepository.Get(x => x.UserName == email || x.Email == email);

                    // UPSERT: tồn tại => UPDATE + ENSURE ROLE (Parent)
                    if (existParent != null)
                    {
                        parentEmailToId[email] = existParent.Id;

                        if (!dryRun)
                        {
                            if (!string.IsNullOrWhiteSpace(fullName)) existParent.FullName = fullName;
                            existParent.Gender = gender;
                            if (dob != null) existParent.DOB = dob.Value;

                            if (!string.IsNullOrWhiteSpace(phone)) existParent.PhoneNumber = phone;
                            if (!string.IsNullOrWhiteSpace(address)) existParent.Address = address;
                            if (!string.IsNullOrWhiteSpace(idNumber)) existParent.IdNumber = idNumber;

                            existParent.Active = true;
                            existParent.EmailConfirmed = true;

                            await _unitOfWork.UserRepository.Update(existParent);
                            await EnsureUserRoleAsync(existParent.Id, RoleName.Parent);
                            await _unitOfWork.SaveChange();
                        }

                        updatedParents++;
                        continue;
                    }

                    // Validate required
                    if (string.IsNullOrWhiteSpace(fullName) || dob == null)
                    {
                        errors.Add(new { Sheet = "Parents", Row = row, Email = email, Error = "Thiếu FullName hoặc DOB." });
                        continue;
                    }

                    if (dryRun)
                    {
                        parentEmailToId[email] = "DRYRUN";
                        createdParents++;
                        continue;
                    }

                    // Create new parent
                    var parentModel = new UserModel
                    {
                        FullName = fullName,
                        UserName = email,
                        Email = email,
                        Gender = gender,
                        PhoneNumber = phone,
                        Address = address,
                        IdNumber = idNumber,
                        DOB = dob.Value,
                        Active = true,
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = true,
                        ParentId = null
                    };

                    var parentUser = _mapper.Map<User>(parentModel);

                    var reg = await _userManager.RegisterUser(
                        parentUser,
                        defaultPassword,
                        new[] { RoleName.Parent },
                        null,
                        0,
                        StringHelper.GetCurrentAcademicYear()
                    );

                    if (reg == RegisterStatus.Succeeded)
                    {
                        parentEmailToId[email] = parentUser.Id;
                        createdParents++;
                    }
                    else if (reg == RegisterStatus.ExistUser)
                    {
                        skipped++;
                    }
                    else
                    {
                        errors.Add(new { Sheet = "Parents", Row = row, Email = email, Error = $"RegisterUser fail: {reg}" });
                    }
                }

                // =========================================================
                // 2) IMPORT / UPSERT STUDENTS
                // =========================================================
                var studentLastRow = wsStudents.Dimension?.End.Row ?? 0;
                for (int row = 3; row <= studentLastRow; row++)
                {
                    var fullName = GetText(wsStudents, row, 1);
                    var email = GetText(wsStudents, row, 2);
                    var gender = ParseGender(GetText(wsStudents, row, 3));
                    var dob = ReadDate(wsStudents, row, 4);
                    var parentEmail = GetText(wsStudents, row, 5);
                    var className = GetText(wsStudents, row, 6);
                    var academicYear = GetText(wsStudents, row, 7);
                    var idNumber = GetText(wsStudents, row, 8);

                    if (string.IsNullOrWhiteSpace(email)) break;

                    if (string.IsNullOrWhiteSpace(academicYear))
                        academicYear = StringHelper.GetCurrentAcademicYear();

                    // validate required fields for student row
                    if (string.IsNullOrWhiteSpace(fullName) || dob == null ||
                        string.IsNullOrWhiteSpace(parentEmail) ||
                        string.IsNullOrWhiteSpace(className) ||
                        string.IsNullOrWhiteSpace(academicYear))
                    {
                        errors.Add(new { Sheet = "Students", Row = row, Email = email, Error = "Thiếu FullName/DOB/ParentEmail/ClassName/AcademicYear." });
                        continue;
                    }

                    // Resolve parentId
                    string parentId = null;
                    if (parentEmailToId.TryGetValue(parentEmail, out var pid))
                    {
                        parentId = pid;
                    }
                    else
                    {
                        var p = await _unitOfWork.UserRepository.Get(x => x.UserName == parentEmail || x.Email == parentEmail);
                        if (p == null)
                        {
                            errors.Add(new { Sheet = "Students", Row = row, Email = email, ParentEmail = parentEmail, Error = "ParentEmail không tồn tại (chưa import hoặc không có trong DB)." });
                            continue;
                        }
                        parentId = p.Id;
                        parentEmailToId[parentEmail] = parentId;
                    }

                    // Resolve class
                    var classEntity = await _unitOfWork.ClassRepository.Get(x => x.Name == className);
                    if (classEntity == null)
                    {
                        errors.Add(new { Sheet = "Students", Row = row, Email = email, ClassName = className, Error = "ClassName không tồn tại trong bảng Classes." });
                        continue;
                    }

                    var existStudent = await _unitOfWork.UserRepository.Get(x => x.UserName == email || x.Email == email);

                    // UPSERT: tồn tại => UPDATE + ENSURE role + UPDATE StudentClass + ENSURE chat
                    if (existStudent != null)
                    {
                        if (!dryRun)
                        {
                            if (!string.IsNullOrWhiteSpace(fullName)) existStudent.FullName = fullName;
                            existStudent.Gender = gender;
                            if (dob != null) existStudent.DOB = dob.Value;

                            if (!string.IsNullOrWhiteSpace(idNumber)) existStudent.IdNumber = idNumber;
                            existStudent.Active = true;
                            existStudent.EmailConfirmed = true;

                            if (!string.IsNullOrWhiteSpace(parentId) && parentId != "DRYRUN" && existStudent.ParentId != parentId)
                                existStudent.ParentId = parentId;

                            await _unitOfWork.UserRepository.Update(existStudent);
                            await EnsureUserRoleAsync(existStudent.Id, RoleName.Student);

                            // Update StudentClass for this academicYear -> ensure đúng class
                            var scList = (await _unitOfWork.StudentClassRepository
                                .FindBy(x => x.StudentId == existStudent.Id && x.AcademicYear == academicYear))
                                .ToList();

                            if (scList.Count == 0)
                            {
                                await _unitOfWork.StudentClassRepository.Add(new StudentClass
                                {
                                    StudentId = existStudent.Id,
                                    ClassId = classEntity.Id,
                                    AcademicYear = academicYear
                                });
                            }
                            else
                            {
                                // nếu có record nhưng class khác => replace
                                if (scList.Any(x => x.ClassId != classEntity.Id))
                                {
                                    await _unitOfWork.StudentClassRepository.BulkDelete(scList);
                                    await _unitOfWork.StudentClassRepository.Add(new StudentClass
                                    {
                                        StudentId = existStudent.Id,
                                        ClassId = classEntity.Id,
                                        AcademicYear = academicYear
                                    });
                                }
                            }

                            // Ensure chat (parent vào group lớp + group riêng GVCN-PH)
                            if (!string.IsNullOrWhiteSpace(parentId) && parentId != "DRYRUN")
                                await EnsureParentChatGroupsAsync(parentId, classEntity, academicYear);

                            await _unitOfWork.SaveChange();
                        }

                        updatedStudents++;
                        continue;
                    }

                    if (dryRun)
                    {
                        createdStudents++;
                        continue;
                    }

                    // Create new student
                    var studentModel = new UserModel
                    {
                        FullName = fullName,
                        UserName = email,
                        Email = email,
                        Gender = gender,
                        DOB = dob.Value,
                        IdNumber = idNumber ?? "",
                        Active = true,
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = false,
                        ParentId = parentId == "DRYRUN" ? null : parentId
                    };

                    var studentUser = _mapper.Map<User>(studentModel);

                    var regStudent = await _userManager.RegisterUser(
                        studentUser,
                        defaultPassword,
                        new[] { RoleName.Student },
                        null,
                        classEntity.Id,
                        academicYear
                    );

                    if (regStudent == RegisterStatus.Succeeded)
                    {
                        createdStudents++;

                        if (!string.IsNullOrWhiteSpace(parentId) && parentId != "DRYRUN")
                            await EnsureParentChatGroupsAsync(parentId, classEntity, academicYear);

                        await _unitOfWork.SaveChange();
                    }
                    else if (regStudent == RegisterStatus.ExistUser)
                    {
                        skipped++;
                    }
                    else
                    {
                        errors.Add(new { Sheet = "Students", Row = row, Email = email, Error = $"RegisterUser fail: {regStudent}" });
                    }
                }

                // =========================================================
                // 3) IMPORT / UPSERT TEACHERS (OPTIONAL)
                // =========================================================
                if (wsTeachers != null)
                {
                    var teacherLastRow = wsTeachers.Dimension?.End.Row ?? 0;

                    for (int row = 3; row <= teacherLastRow; row++)
                    {
                        var fullName = GetText(wsTeachers, row, 1);
                        var email = GetText(wsTeachers, row, 2);

                        var genderRaw = GetText(wsTeachers, row, 3);         // optional
                        var gender = ParseGender(genderRaw);

                        var dob = ReadDate(wsTeachers, row, 4);              // required
                        var phone = GetText(wsTeachers, row, 5);             // optional
                        var address = GetText(wsTeachers, row, 6);           // optional
                        var idNumber = GetText(wsTeachers, row, 7);          // optional

                        var homeRoomClassName = GetText(wsTeachers, row, 8); // optional
                        var academicYear = GetText(wsTeachers, row, 9);      // optional (required only when homeroom is filled)

                        if (string.IsNullOrWhiteSpace(email)) break;

                        // Rule: If has HomeRoomClassName => AcademicYear is required
                        bool doHomeroomAssign = !string.IsNullOrWhiteSpace(homeRoomClassName);
                        if (doHomeroomAssign && string.IsNullOrWhiteSpace(academicYear))
                        {
                            errors.Add(new
                            {
                                Sheet = "Teachers",
                                Row = row,
                                Email = email,
                                HomeRoomClassName = homeRoomClassName,
                                Error = "Có HomeRoomClassName thì phải điền AcademicYear. Hàng này vẫn import giáo viên nhưng bỏ qua gán lớp chủ nhiệm."
                            });

                            doHomeroomAssign = false; // still create/update teacher, but skip class/year actions
                        }

                        // Dùng cho RegisterUser (nếu không gán lớp thì year không quan trọng -> lấy current)
                        var registerAcademicYear = !string.IsNullOrWhiteSpace(academicYear)
                            ? academicYear
                            : StringHelper.GetCurrentAcademicYear();

                        var existTeacher = await _unitOfWork.UserRepository.Get(x => x.UserName == email || x.Email == email);

                        // UPSERT
                        if (existTeacher != null)
                        {
                            if (!dryRun)
                            {
                                if (!string.IsNullOrWhiteSpace(fullName)) existTeacher.FullName = fullName;

                                // optional fields: only update when user filled in Excel
                                if (!string.IsNullOrWhiteSpace(genderRaw)) existTeacher.Gender = gender;
                                if (dob != null) existTeacher.DOB = dob.Value;

                                if (!string.IsNullOrWhiteSpace(phone)) existTeacher.PhoneNumber = phone;
                                if (!string.IsNullOrWhiteSpace(address)) existTeacher.Address = address;
                                if (!string.IsNullOrWhiteSpace(idNumber)) existTeacher.IdNumber = idNumber;

                                existTeacher.Active = true;
                                existTeacher.EmailConfirmed = true;

                                await _unitOfWork.UserRepository.Update(existTeacher);
                                await EnsureUserRoleAsync(existTeacher.Id, RoleName.Teacher);

                                if (doHomeroomAssign)
                                {
                                    var classEntity = await _unitOfWork.ClassRepository.Get(x => x.Name == homeRoomClassName);
                                    if (classEntity == null)
                                    {
                                        errors.Add(new { Sheet = "Teachers", Row = row, Email = email, ClassName = homeRoomClassName, Error = "HomeRoomClassName không tồn tại trong bảng Classes." });
                                    }
                                    else
                                    {
                                        classEntity.HomeRoomTeacherId = existTeacher.Id;
                                        await _unitOfWork.ClassRepository.Update(classEntity);

                                        await EnsureTeacherInClassGroupAsync(existTeacher.Id, classEntity);
                                        await EnsurePrivateGroupsForAllParentsInClassAsync(classEntity, academicYear); // academicYear chắc chắn != null ở đây
                                    }
                                }

                                await _unitOfWork.SaveChange();
                            }

                            updatedTeachers++;
                            continue;
                        }

                        // Validate required
                        if (string.IsNullOrWhiteSpace(fullName) || dob == null)
                        {
                            errors.Add(new { Sheet = "Teachers", Row = row, Email = email, Error = "Thiếu TeacherFullName hoặc DOB." });
                            continue;
                        }

                        if (dryRun)
                        {
                            createdTeachers++;
                            continue;
                        }

                        // Create new teacher (insert only required; optional fields set only if provided)
                        var teacherModel = new UserModel
                        {
                            FullName = fullName,
                            UserName = email,
                            Email = email,
                            DOB = dob.Value,
                            Active = true,
                            EmailConfirmed = true,
                            PhoneNumberConfirmed = true,
                            ParentId = null,
                            Gender = !string.IsNullOrWhiteSpace(genderRaw) ? gender : Gender.None,
                        };

                        if (!string.IsNullOrWhiteSpace(phone)) teacherModel.PhoneNumber = phone;
                        if (!string.IsNullOrWhiteSpace(address)) teacherModel.Address = address;
                        if (!string.IsNullOrWhiteSpace(idNumber)) teacherModel.IdNumber = idNumber;

                        var teacherUser = _mapper.Map<User>(teacherModel);

                        var regTeacher = await _userManager.RegisterUser(
                            teacherUser,
                            defaultPassword,
                            new[] { RoleName.Teacher },
                            null,
                            0,
                            registerAcademicYear
                        );

                        if (regTeacher == RegisterStatus.Succeeded)
                        {
                            createdTeachers++;

                            if (doHomeroomAssign)
                            {
                                var classEntity = await _unitOfWork.ClassRepository.Get(x => x.Name == homeRoomClassName);
                                if (classEntity == null)
                                {
                                    errors.Add(new { Sheet = "Teachers", Row = row, Email = email, ClassName = homeRoomClassName, Error = "HomeRoomClassName không tồn tại trong bảng Classes." });
                                }
                                else
                                {
                                    classEntity.HomeRoomTeacherId = teacherUser.Id;
                                    await _unitOfWork.ClassRepository.Update(classEntity);

                                    await EnsureTeacherInClassGroupAsync(teacherUser.Id, classEntity);
                                    await EnsurePrivateGroupsForAllParentsInClassAsync(classEntity, academicYear);
                                }
                            }

                            await _unitOfWork.SaveChange();
                        }
                        else if (regTeacher == RegisterStatus.ExistUser)
                        {
                            skipped++;
                        }
                        else
                        {
                            errors.Add(new { Sheet = "Teachers", Row = row, Email = email, Error = $"RegisterUser fail: {regTeacher}" });
                        }
                    }
                }


                var summary = new
                {
                    DryRun = dryRun,
                    CreatedParents = createdParents,
                    UpdatedParents = updatedParents,
                    CreatedStudents = createdStudents,
                    UpdatedStudents = updatedStudents,
                    CreatedTeachers = createdTeachers,
                    UpdatedTeachers = updatedTeachers,
                    Skipped = skipped,
                    ErrorCount = errors.Count,
                    Errors = errors.Take(200)
                };

                return BaseResponse.Ok(summary, errors.Count == 0, errors.Count == 0 ? "Import thành công" : "Import xong nhưng có lỗi (xem Errors).");
            }
            catch (Exception ex)
            {
                _logger.Error("ImportUsersFromExcel_EPPlus failed: {@ex}" + ex);
                return BaseResponse.Ok("Import thất bại: " + ex.Message, false);
            }

            // =========================
            // Local helpers
            // =========================
            static string GetText(ExcelWorksheet ws, int row, int col)
                => (ws.Cells[row, col].Text ?? "").Trim();

            static DateTime? ReadDate(ExcelWorksheet ws, int row, int col)
            {
                var v = ws.Cells[row, col].Value;
                if (v == null) return null;

                if (v is double d)
                {
                    try { return DateTime.FromOADate(d).Date; } catch { }
                }
                if (v is DateTime dt) return dt.Date;

                var s = (ws.Cells[row, col].Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(s)) return null;

                if (DateTime.TryParse(s, out var parsed)) return parsed.Date;
                if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2)) return dt2.Date;
                if (DateTime.TryParseExact(s, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3)) return dt3.Date;

                return null;
            }

            static Gender ParseGender(string raw)
            {
                if (string.IsNullOrWhiteSpace(raw)) return Gender.None;

                raw = raw.Trim();
                if (Enum.TryParse(raw, true, out Gender gByName))
                    return gByName;

                var s = raw.ToLowerInvariant();
                if (s is "nam" or "male" or "m" or "1") return Gender.Male;
                if (s is "nữ" or "nu" or "nư" or "female" or "f" or "0") return Gender.Female;
                return Gender.None;
            }
        }


        public async Task RevokeToken(string refreshToken, string ipAddress, HttpContext httpContext)
        {

            var user = await _userManager.GetUserByRefreshToken(refreshToken);
            // return false if no user found with token or token is not active
            if (user == null) return;
            var refreshTokenByUser = user.RefreshTokens.FirstOrDefault(x => x.Token == refreshToken);
            refreshTokenByUser.Revoked = DateTime.Now;
            refreshTokenByUser.Expires = DateTime.Now;
            // revoke token and save
            //var cacheToken = _cachingService.GetEntry<List<UserTokenModel>>(string.Format(CachingEntityName.User_AccessToken, user.Id));
            //if (cacheToken == null)
            //	return;
            //cacheToken = cacheToken.Where(x => x.RefrestToken != refreshToken).ToList();
            //if (cacheToken.Count < 1)
            //{
            //	_cachingService.ClearEntry(string.Format(CachingEntityName.User_AccessToken, user.Id));
            //}
            //else
            //{
            //	_cachingService.AddEntry(string.Format(CachingEntityName.User_AccessToken, user.Id), cacheToken);
            //}
            await _unitOfWork.RefreshTokenRepository.Update(refreshTokenByUser);
            await _unitOfWork.SaveChange();
            return;
        }



        //public async Task<BaseResponse> ForgotPassword(ForgotPasswordViewModel model)
        //{
        //    try
        //    {
        //        var user = await _unitOfWork.UserRepository.Get(x => x.UserName == model.UserName);
        //        if (user == null)
        //            return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);

        //        var password = PasswordGenerator.GeneratePassword(true, true, true, true, false, 8);
        //        var passwordHash = _appUserManager.PasswordHasher.HashPassword(user, password);
        //        user.PasswordHash = passwordHash;

        //        var mailConfig = new MailConfig()
        //        {
        //            EmailFrom = _configuration.GetValue<string>("EmailConfig:EmailFrom"),
        //            EnableSsl = _configuration.GetValue<bool>("EmailConfig:EnableSsl"),
        //            Port = _configuration.GetValue<int>("EmailConfig:Port"),
        //            Host = _configuration.GetValue<string>("EmailConfig:Host"),
        //            Username = _configuration.GetValue<string>("EmailConfig:Username"),
        //            Password = _configuration.GetValue<string>("EmailConfig:Password"),
        //            EmailSenderName = _configuration.GetValue<string>("EmailConfig:EmailSenderName"),
        //            EmailSubject = "",
        //            MailTo = user.UserName,
        //            EmailBody = $"<p>Mật khẩu mới của bạn là: {password}<p>"
        //        };
        //        await _unitOfWork.UserRepository.Update(user);
        //        await _unitOfWork.SaveChange();
        //        var result = _emailSender.SendEmail(mailConfig);
        //        if (!result)
        //            return BaseResponse.Ok("Gửi email password thất bại", false);
        //        return BaseResponse.Ok("Thành công, mật khẩu sẽ được gửi về email của bạn.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error("send email to get new password failed:{@ex}" + ex);
        //        return null;
        //    }
        //}

        //public async Task<AuthenticationResponse> LoginByAdmin(LoginModel model)
        //{
        //    try
        //    {
        //        var user = await _unitOfWork.UserRepository.Get(x => x.UserName == model.Username && !x.IsDeleted);
        //        if (user == null)
        //            return null;
        //        if (!await _userManager.CheckPasswordAsync(user, model.Password))
        //            return null;
        //        var tokenHandler = new JwtSecurityTokenHandler();
        //        JwtSecurityToken jwtSecurityToken = _userManager.GenerateJWToken(user, PurchaseMethod.CBH, false, DateTime.Now.AddMinutes(_jwtOptions.DurationInMinutes));
        //        var response = new AuthenticationResponse()
        //        {
        //            JWToken = tokenHandler.WriteToken(jwtSecurityToken),
        //            ExpiredAt = jwtSecurityToken.ValidTo.ToString("o"),
        //        };
        //        //var cacheToken = _cachingService.GetEntry<List<UserTokenModel>>(string.Format(CachingEntityName.User_AccessToken, user.Id));
        //        //var tokenAddCache = new UserTokenModel() { Token = response.JWToken, RefrestToken = "", Expires = jwtSecurityToken.ValidTo };
        //        //if (cacheToken != null)
        //        //	cacheToken.Add(tokenAddCache);
        //        //else
        //        //	cacheToken = new List<UserTokenModel>() { tokenAddCache };
        //        //_cachingService.AddEntry(string.Format(CachingEntityName.User_AccessToken, user.Id), cacheToken);
        //        return response;
        //    }
        //    catch
        //    {
        //        return null;
        //    }
        //}

        #region AuthenTwoFactor

        public async Task<BaseResponse> EnableTwoFactor(EnableAuthenticatorModel model)
        {
            try
            {
                var user = await GetCurrentUser();
                if (user == null) return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);
                if (model == null)
                {
                    var result = await LoadSharedKeyAndQrCodeUriAsync(user.UserName);
                    return BaseResponse.Ok(result, false, "Thông tin không hợp lệ");
                }
                var verificationCode = model.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

                var is2faTokenValid = await VerifyTwoFactorTokenAsync(user, verificationCode);
                if (!is2faTokenValid)
                {
                    var result = await LoadSharedKeyAndQrCodeUriAsync(user.UserName);
                    return BaseResponse.Ok(result, false, "Mã xác minh không hợp lệ");
                }
                await SetTwoFactorEnabledAsync(user.UserName, true);
                var recoveryCodes = await GenerateNewTwoFactorRecoveryCodesAsync(user.UserName, 10);
                return BaseResponse.Ok(recoveryCodes.Data, true, "Xác thực thành công");
            }
            catch (Exception ex)
            {
                _logger.Error("Enable authen fail: {@ex}" + ex);
                return null;
            }
        }

        public async Task<BaseResponse> Login2FA(LoginWith2faModel model, string ipAddress, HttpContext httpContext)
        {
            try
            {
                var user = await GetCurrentUser();
                if (user == null)
                    return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);


                var authenticatorCode = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

                var is2faTokenValid = await VerifyTwoFactorTokenAsync(user, authenticatorCode);
                if (!is2faTokenValid)
                {
                    return BaseResponse.Ok("Mã xác minh không hợp lệ", false);
                }

                if (model.RememberMachine)
                {
                    var deviceToken = CookieHelper.GenerateDeviceCookie(user.Id, user.UserName, ipAddress);
                    var tokenHandler = new JwtSecurityTokenHandler();
                    JwtSecurityToken jwtSecurityToken = await _userManager.GenerateJWToken(user, null, true);

                    return BaseResponse.Ok(new
                    {
                        deviceToken = deviceToken,
                        token = tokenHandler.WriteToken(jwtSecurityToken)
                    }, true, "Đăng nhập với mã xác thực thành công");
                }
                else
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    JwtSecurityToken jwtSecurityToken = await _userManager.GenerateJWToken(user, null, true);
                    return BaseResponse.Ok(new
                    {
                        token = tokenHandler.WriteToken(jwtSecurityToken)
                    }, true, "Đăng nhập với mã xác thực thành công");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Login 2 fa failed:{@ex}" + ex);
                return null;
            }
        }

        public async Task<EnableAuthenticatorModel> LoadSharedKeyAndQrCodeUriAsync(string userName)
        {
            var user = await _appUserManager.FindByNameAsync(userName);
            var model = new EnableAuthenticatorModel();
            var unformattedKey = await _appUserManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(unformattedKey))
            {
                await _appUserManager.ResetAuthenticatorKeyAsync(user);
                unformattedKey = await _appUserManager.GetAuthenticatorKeyAsync(user);
            }

            model.SharedKey = FormatKey(unformattedKey);
            model.QRCode = GenerateQrCodeUrl(GenerateQrCodeUri(user.UserName, unformattedKey));
            return model;
        }

        public async Task<bool> VerifyTwoFactorTokenAsync(UserModel userModel, string verifyCode)
        {
            //var user = _mapper.Map<User>(userModel);
            var is2faTokenValid = await _appUserManager.VerifyTwoFactorTokenAsync(
               userModel, _appUserManager.Options.Tokens.AuthenticatorTokenProvider, verifyCode);
            return is2faTokenValid;
        }

        public async Task<IdentityResult> SetTwoFactorEnabledAsync(string userName, bool flag)
        {
            var user = await _appUserManager.FindByNameAsync(userName);
            return await _appUserManager.SetTwoFactorEnabledAsync(user, flag);
        }

        public async Task<BaseResponse> GenerateNewTwoFactorRecoveryCodesAsync(string userName, int num)
        {
            try
            {
                var user = await _appUserManager.FindByNameAsync(userName);
                if (user == null)
                    return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);
                if (!user.TwoFactorEnabled)
                    return BaseResponse.Ok("Không thể tạo mã khôi phục do chưa bật xác thực 2 lớp", false);
                var recoveryCodes = await _appUserManager.GenerateNewTwoFactorRecoveryCodesAsync(user, num);
                if (recoveryCodes != null)
                    return BaseResponse.Ok(recoveryCodes.ToArray());
                return BaseResponse.Ok("Tạo mã khôi phục thất bại", false);
            }
            catch (Exception ex)
            {
                _logger.Error("Get recovery code failed:{@ex}" + ex);
                return null;
            }

        }

        //public async Task<UserLoginResultModel> Login2FA(string userName)
        //{
        //    var resultLogin = new UserLoginResultModel();
        //    if (string.IsNullOrWhiteSpace(userName))
        //    {
        //        resultLogin.LoginStatus = LoginStatus.None;
        //        return resultLogin;
        //    }
        //    var user = await _appUserManager.FindByNameAsync(userName);

        //    if (user != null && !user.IsDeleted && (await _appUserManager.IsEmailConfirmedAsync(user) || await _appUserManager.IsPhoneNumberConfirmedAsync(user)))
        //    {
        //        user.LastLogin = DateTime.Now;
        //        await _appUserManager.UpdateAsync(user);
        //        resultLogin.LoginStatus = LoginStatus.Succeeded;
        //        if (IsUserInRoleAsync(_mapper.Map<UserModel>(user), RoleName.Admin).Result)
        //        {
        //            resultLogin.RoleName = RoleName.Admin;
        //        }
        //        resultLogin.FullName = user.FullName;
        //        resultLogin.Email = user.Email;
        //        var roles = await _appUserManager.GetRolesAsync(user);
        //        var claims = new[]
        //        {
        //            new Claim(ClaimTypes.Email, user.Email),
        //            new Claim(ClaimTypes.Name, userName),
        //            new Claim(ClaimTypes.Role, roles[0])
        //        };
        //        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        //        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
        //        var token = new JwtSecurityToken(
        //            issuer: _jwtOptions.Issuer,
        //            audience: _jwtOptions.Audience,
        //            //issuer: _config["Tokens:Key"],
        //            //audience: _config["Tokens:Key"],
        //            claims: claims,
        //            expires: DateTime.Now.AddDays(300),
        //            signingCredentials: signingCredentials
        //            );
        //        //resultLogin.Jwt = token;
        //        resultLogin.Jwt = new JwtSecurityTokenHandler().WriteToken(token);
        //        return resultLogin;
        //    }
        //    resultLogin.LoginStatus = LoginStatus.None;
        //    return resultLogin;
        //}
        public async Task ResetAuthenticatorKeyAsync(string userName)
        {
            var user = await _appUserManager.FindByNameAsync(userName);
            await _appUserManager.ResetAuthenticatorKeyAsync(user);
        }

        public async Task<BaseResponse> TwoFactorRecoveryCodeSignInAsync(string userName, LoginWithRecoveryCodeViewModel model, string ipAddress, HttpContext httpContext)
        {
            try
            {
                var user = await _appUserManager.FindByNameAsync(userName);
                if (user == null)
                    return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);

                var recoveryCode = model.RecoveryCode.Replace(" ", string.Empty);
                var is2faTokenValid = await _appUserManager.RedeemTwoFactorRecoveryCodeAsync(user, recoveryCode);
                if (!is2faTokenValid.Succeeded)
                {
                    return BaseResponse.Ok("Mã xác minh không hợp lệ", false);
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtSecurityToken = await _userManager.GenerateJWToken(user, null, true);

                return BaseResponse.Ok(new
                {
                    token = tokenHandler.WriteToken(jwtSecurityToken)
                }, true, "Đăng nhập với mã xác thực thành công");
            }
            catch (Exception ex)
            {
                _logger.Error("Login with recovery code failed:{@ex}" + ex);
                return null;
            }

        }

        public async Task<PagingResultDto<UsersAdminDetail>> GetUsersAdminForAction(string searchKey, int pageIndex, int pageSize)
        {
            try
            {
                var users = await _userManager.GetAllUserByRoles(RoleName.Admin, RoleName.Parent);

                if (!string.IsNullOrWhiteSpace(searchKey))
                {
                    searchKey = searchKey.Trim().ToLower();
                    users = users.Where(x => !x.IsDeleted || x.FullName != null && x.FullName.ToLower().Contains(searchKey) || x.Company != null && x.Company.ToLower().Contains(searchKey) || x.Email != null && x.Email.ToLower().Contains(searchKey)).ToList();
                }
                var result = users.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<UsersAdminDetail>(h)).ToList();
                return new PagingResultDto<UsersAdminDetail>(users.Count(), result);
            }
            catch (Exception ex)
            {
                var errorObject = new { searchKey };
                _logger.Error("Get user admin for action failed: errorObject-{@errorObject}, ex-{@ex}" + errorObject + ex);
                return null;
            }
        }
        #endregion

        #region Login CPL

        public async Task<BaseResponse> GetKeyToCPL(string userId)
        {
            try
            {
                var model = new AuthenKeyCPL()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Expired = DateTime.Now.AddMinutes(5)
                };
                _dbAuthenCPLCollection.InsertOne(model);
                return BaseResponse.Ok(model.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Redirect to CPL failed, ex: {@ex}" + ex);
                return null;
            }
        }

        public async Task<BaseResponse> GetUserInfoToCPL(string id)
        {
            try
            {
                var authenKey = (await _dbAuthenCPLCollection.FindAsync(x => x.Id == id && x.Expired >= DateTime.Now)).FirstOrDefault();
                if (authenKey == null)
                    return BaseResponse.Ok("Mã đăng nhập không tồn tại hoặc hết hạn", false);

                var user = await _unitOfWork.UserRepository.Get(x => x.Id == authenKey.UserId && !x.IsDeleted);
                if (user == null)
                    return BaseResponse.Ok(ErrorMessage.US29.GetDisplayName(), false);

                var response = new AuthenticationCPLResponse()
                {
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    IdNumber = user.IdNumber,
                    Address = user.Address,
                    MBCif = user.MBCif,
                    MBSession = user.MBSession
                };
                await _dbAuthenCPLCollection.DeleteOneAsync(Builders<AuthenKeyCPL>.Filter.Eq("_id", id));
                return BaseResponse.Ok(response);
            }
            catch (Exception ex)
            {
                _logger.Error("Redirect to CPL failed, ex: {@ex}" + ex);
                return null;
            }
        }
        #endregion

        #region Authen2FaMVC
        public async Task<TwoFactorAuthenticationModel> GetTwoFactorAuthentication(UserModel userModel)
        {
            var user = _mapper.Map<User>(userModel);
            var model = new TwoFactorAuthenticationModel()
            {
                HasAuthenticator = await _appUserManager.GetAuthenticatorKeyAsync(user) != null,
                Is2faEnabled = user.TwoFactorEnabled,
                RecoveryCodesLeft = await _appUserManager.CountRecoveryCodesAsync(user)
            };
            return model;
        }

        public async Task<UserModel> GetTwoFactorAuthenticationUserAsync()
        {
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            var userModel = _mapper.Map<UserModel>(user);
            return userModel;
        }
        public async Task<SignInResult> TwoFactorAuthenticatorSignInAsync(string authenticatorCode, bool rememberMe, bool rememberMachine)
        {
            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(authenticatorCode, rememberMe, rememberMachine);

            return result;
        }

        public async Task<UserLoginResultModel> Login2FAMVC(string userName)
        {
            var resultLogin = new UserLoginResultModel();
            if (string.IsNullOrWhiteSpace(userName))
            {
                resultLogin.LoginStatus = LoginStatus.None;
                return resultLogin;
            }
            var user = await _appUserManager.FindByNameAsync(userName);

            if (user != null && !user.IsDeleted && (await _appUserManager.IsEmailConfirmedAsync(user) || await _appUserManager.IsPhoneNumberConfirmedAsync(user)))
            {
                user.LastLogin = DateTime.Now;
                await _appUserManager.UpdateAsync(user);
                resultLogin.LoginStatus = LoginStatus.Succeeded;
                if (IsUserInRoleAsync(_mapper.Map<UserModel>(user), RoleName.Admin).Result)
                {
                    resultLogin.RoleName = RoleName.Admin;
                }
                resultLogin.FullName = user.FullName;
                resultLogin.Email = user.Email;
                var roles = await _appUserManager.GetRolesAsync(user);
                var claims = new[]
                {
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, userName),
                    new Claim(ClaimTypes.Role, roles[0])
                };
                var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
                var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    issuer: _jwtOptions.Issuer,
                    audience: _jwtOptions.Audience,
                    //issuer: _config["Tokens:Key"],
                    //audience: _config["Tokens:Key"],
                    claims: claims,
                    expires: DateTime.Now.AddDays(300),
                    signingCredentials: signingCredentials
                    );
                //resultLogin.Jwt = token;
                resultLogin.Jwt = new JwtSecurityTokenHandler().WriteToken(token);
                return resultLogin;
            }
            resultLogin.LoginStatus = LoginStatus.None;
            return resultLogin;
        }
        public async Task<SignInResult> TwoFactorRecoveryCodeSignInAsyncMVC(string recoveryCode)
        {
            return await _signInManager.TwoFactorRecoveryCodeSignInAsync(recoveryCode);
        }



        #endregion

        #region Private


        private string GenerateQrCodeUrl(string uri)
        {
            var barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options.Width = 200;
            barcodeWriter.Options.Height = 200;


            var barcodeBitmap = barcodeWriter.Write(uri);

            // Chuyển đổi bitmap sang base64
            using (var memoryStream = new MemoryStream())
            {
                barcodeBitmap.Save(memoryStream, ImageFormat.Png);
                var base64String = Convert.ToBase64String(memoryStream.ToArray());
                return $"data:image/png;base64,{base64String}";
            }
        }

        private string FormatKey(string unformattedKey)
        {
            var result = new StringBuilder();
            int currentPosition = 0;
            while (currentPosition + 4 < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition, 4)).Append(" ");
                currentPosition += 4;
            }
            if (currentPosition < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition));
            }

            return result.ToString().ToLowerInvariant();
        }

        private string GenerateQrCodeUri(string email, string unformattedKey)
        {
            return string.Format(
            AuthenticatorUriFormat,
                _urlEncoder.Encode("ViettinInsurance"),
                _urlEncoder.Encode(email),
                unformattedKey);
        }

     
        #endregion

    }
}
