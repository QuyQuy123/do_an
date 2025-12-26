using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using UniversityManagement.Common;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using static UniversityManagement.Common.Constants;
using static UniversityManagement.Common.Helpers.StringHelper;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Business.Common
{
    public interface IUserManager
    {
        //CREATE
        Task<RegisterStatus> RegisterUser(User user, string password, string[] roleNames, SysAdmin sysAdmin, int classId, string AcademicYear);

        //READ
        Task<LoginStatus> LoginUserAsync(string userName, string password, bool isRemember, bool lockoutOnFailure);
        Task<User> GetUserById(string userId);
        Task<User> GetUserByName(string userName);
        Task<User> GetUserByNameRepo(string userName);
        Task<bool> IsInRole(User user, string roleName);
        Task<bool> ResetPassword(string userName, string newPassword);
        Task<User> GetCurrentUser();
        bool IsSignedIn(ClaimsPrincipal user, bool isClient);
        Task<List<User>> GetAllUserByRoles(params string[] roles);
        Task<List<string>> GetRoleUser(User user);
        //UPDATE
        Task UpdateUser(User user);
        Task UpdateSecurityStamp(string userName);
        /// <summary>
        /// Reset All authentications from others devices
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<bool> CheckPasswordAsync(User user, string password);
        Task<User> GetUserByRefreshToken(string token);
        Task<JwtSecurityToken> GenerateJWToken(User user, DateTime? expires = null, bool isTwoFactorAuthenticated = false, bool isNew = false);
        string GenerateRefreshToken();
        DateTime GenerateRefreshTokenExpireTime();
    }


    public class UserManager : IUserManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _appUserManager;
        private readonly SignInManager<User> _signInManager;
        private readonly JWTOptions _jwtOptions;

        public UserManager(IUnitOfWork unitOfWork, UserManager<User> appUserManager, SignInManager<User> signInManager, IOptions<JWTOptions> jwtOptions)
        {
            _unitOfWork = unitOfWork;
            _appUserManager = appUserManager;
            _signInManager = signInManager;
            _jwtOptions = jwtOptions.Value;
        }
        public string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }
        public DateTime GenerateRefreshTokenExpireTime()
        {
            return DateTime.Now.AddDays(3);
        }
        public async Task<JwtSecurityToken> GenerateJWToken(User user, DateTime? expires = null, bool isTwoFactorAuthenticated = false, bool isNew = false)
        {
            string ipAddress = "";
            if (expires == null) expires = DateTime.Now.AddMinutes(100);

            var roles = await _appUserManager.GetRolesAsync(user);
            var claimsRole = roles.Select(x => new Claim("role", x)).ToArray();

            var claimsDefine = new[]
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new Claim("ip", ipAddress)
            };
            if (isNew)
            {
                var newClaims = new Claim("new", "true");
                Array.Resize(ref claimsDefine, claimsDefine.Length + 1);
                claimsDefine[claimsDefine.Length - 1] = newClaims;
            }
            if (isTwoFactorAuthenticated)
            {
                var amrClaims = new Claim("amr", "mfa");
                Array.Resize(ref claimsDefine, claimsDefine.Length + 1);
                claimsDefine[claimsDefine.Length - 1] = amrClaims;
            }
            var claims = claimsDefine.Union(claimsRole).ToArray();
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }

        public async Task<User> GetCurrentUser()
        {
            //if (_httpContextAccessor != null && _httpContextAccessor.HttpContext != null && _httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
            //{
            //    //var user = await _unitOfWork.UserRepository.Get(x => x.UserName == _httpContextAccessor.HttpContext.User.Identity.Name);
            //    //if (user.SecurityStamp != _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "AspNet.Identity.SecurityStamp").Value)
            //    //    return null;
            //    return await _appUserManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
            //}
            return _signInManager.Context.User != null
                   && _signInManager.Context.User.Identity != null
                   && _signInManager.Context.User.Identity.Name != null
                   ? await GetUserByName(_signInManager?.Context?.User?.Identity?.Name) : null;
        }

        public async Task UpdateUser(User user)
        {
            await _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChange();
        }

        /// <summary>
        /// Login user
        /// </summary>
        /// <param name="userName">The username</param>
        /// <param name="password">The password</param>
        /// <param name="isRemember">Is remember user</param>
        /// <param name="lockoutOnFailure">Is lock user when try login false</param>
        /// <returns>Login status</returns>
        public async Task<LoginStatus> LoginUserAsync(string userName, string password, bool isRemember, bool lockoutOnFailure)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception(Messages.DataIsNull);
            }
            var user = await _appUserManager.FindByNameAsync(userName);
            if (user != null && !user.IsDeleted && await _appUserManager.IsPhoneNumberConfirmedAsync(user))
            {
                var result = await _signInManager.PasswordSignInAsync(userName, password, isRemember, lockoutOnFailure);
                //if(result.ToString() == "Failed")
                //{
                //    await _appUserManager.UpdateAsync(user);
                //}    
                if (result.Succeeded)
                {
                    user.LastLogin = DateTime.Now;
                    await _appUserManager.UpdateAsync(user);
                    return LoginStatus.Succeeded;
                }
                else if (result.RequiresTwoFactor)
                {
                    user.LastLogin = DateTime.Now;
                    await _appUserManager.UpdateAsync(user);
                    return LoginStatus.RequiresTwoFactor;
                }
                user.AccessFailedCount++;
                await _appUserManager.UpdateAsync(user);
            }

            return LoginStatus.None;
        }


        public async Task<RegisterStatus> RegisterUser(User user, string password, string[] roleNames, SysAdmin sysAdmin, int classId, string AcademicYear)
        {
            try
            {
                if (user == null || string.IsNullOrWhiteSpace(password))
                {
                    throw new ApplicationException("Can't register user with name " + user.UserName);
                }
                var existUser = await _unitOfWork.UserRepository.Get(u => u.UserName == user.UserName && !u.IsCancelled);
                if (existUser != null)
                {
                    if (existUser.IsDeleted)
                    {
                        var deletedUser = await _appUserManager.FindByIdAsync(existUser.Id);
                        await _appUserManager.RemoveFromRolesAsync(deletedUser, _appUserManager.GetRolesAsync(deletedUser).Result);
                        var deleteUser = await _appUserManager.DeleteAsync(deletedUser);
                        if (!deleteUser.Succeeded)
                        {
                            return RegisterStatus.None;
                        }
                    }
                    else if (existUser.EmailConfirmed || existUser.PhoneNumberConfirmed)
                    {
                        return RegisterStatus.ExistUser;
                    }
                    else
                    {
                        return RegisterStatus.NotVerify;
                    }
                }

                user = _unitOfWork.UserRepository.InitBasicInfo(user);

                var result = await _appUserManager.CreateAsync(user, password);

                if (roleNames.Contains(RoleName.Student))
                {
                    await _unitOfWork.StudentClassRepository.Add(new StudentClass
                    {
                        StudentId = user.Id,
                        ClassId = classId,
                        AcademicYear = AcademicYear
                    });
                    var classById = (await _unitOfWork.ClassRepository.Get(x => x.Id == classId));
                    if (classById == null)
                    {
                        return RegisterStatus.None;
                    }
                    var userParent = await _unitOfWork.UserRepository.Get(x => x.Id == user.ParentId);
                    if (userParent == null)
                    {
                        return RegisterStatus.None;
                    }
                    var userTeacher = await _unitOfWork.UserRepository.Get(x => x.Id == classById.HomeRoomTeacherId);
                    if (userTeacher == null)
                    {
                        return RegisterStatus.None;
                    }
                    var nameChatGroup = userTeacher.FullName + ", " + userParent.FullName + "-" + AcademicYear;
                    var chatGroupParentTeacher = await _unitOfWork.ChatGroupRepository.Get(x => x.Name == nameChatGroup);
                    if (chatGroupParentTeacher == null)
                    {
                        var chatGroup = await _unitOfWork.ChatGroupRepository.Add(new ChatGroup
                        {
                            Name = nameChatGroup,
                            //AcademicYear = AcademicYear
                        });
                        if (chatGroup == null)
                        {
                            return RegisterStatus.None;
                        }
                        var chatGroupByClassName = await _unitOfWork.ChatGroupRepository.Get(x => x.ClassName == classById.Name);
                        if (chatGroupByClassName == null)
                        {
                            return RegisterStatus.None;
                        }
                        var chatGroupUser = new List<ChatGroupUser> {
                            new ChatGroupUser {
                                GroupId = chatGroup.Id,
                                UserId = user.ParentId,
                            },
                                new ChatGroupUser {
                                GroupId = chatGroup.Id,
                                UserId = classById.HomeRoomTeacherId,
                            },
                                new ChatGroupUser {
                                GroupId = chatGroupByClassName.Id,
                                UserId = user.ParentId,
                            }
                        };
                        await _unitOfWork.ChatGroupUserRepository.BulkInsert(chatGroupUser);
                    }

                }
                await _appUserManager.SetLockoutEnabledAsync(user, false);
                if (result.Succeeded)
                {
                    foreach (var role in roleNames) await _appUserManager.AddToRoleAsync(user, role);
                    if (sysAdmin != null)
                    {
                        await _unitOfWork.SysAdminRepository.Add(sysAdmin);
                        await _unitOfWork.SaveChange();
                    }
                    return RegisterStatus.Succeeded;
                }
                return RegisterStatus.None;
            }
            catch (Exception ex)
            {
                return RegisterStatus.None;
            }

        }

        public async Task UpdateSecurityStamp(string userName)
        {
            var user = await _appUserManager.FindByNameAsync(userName);
            await _appUserManager.UpdateSecurityStampAsync(user);
        }


        public async Task<bool> ResetPassword(string userName, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(newPassword))
            {
                throw new ApplicationException($"Unable to load user with name '{userName}'.");
            }

            var user = await _appUserManager.FindByNameAsync(userName);
            if (user == null)
            {
                throw new ApplicationException($"Unable to load user with name '{userName}'.");
            }
            var token = await _appUserManager.GeneratePasswordResetTokenAsync(user);
            var result = await _appUserManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
            {
                // await _signInManager.SignInAsync(user, isPersistent: false);
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<User> GetUserById(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            var user = await _unitOfWork.UserRepository.Get(u => u.Id == userId && !u.IsDeleted, "UserRoles.Role");

            return user;
        }

        public async Task<User> GetUserByName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return null;
            }
            var user = await _unitOfWork.UserRepository.Get(x => x.UserName == userName && !x.IsDeleted);
            return user;
        }

        public async Task<User> GetUserByNameRepo(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return null;
            }

            var user = await _unitOfWork.UserRepository.FindBy(x => x.UserName.Equals(userName));

            return user.FirstOrDefault();
        }

        public async Task<bool> IsInRole(User user, string roleName)
        {
            if (user == null || string.IsNullOrWhiteSpace(roleName))
            {
                return false;
            }

            return await _appUserManager.IsInRoleAsync(user, roleName);
        }


        public bool IsSignedIn(ClaimsPrincipal user, bool isClient)
        {
            var signIn = _signInManager.IsSignedIn(user);
            //return _signInManager.IsSignedIn(user);
            if (signIn && isClient && user.IsInRole(RoleName.Parent))
            {
                return true;
            }

            if (signIn && !isClient && (user.IsInRole(RoleName.Admin) || user.IsInRole(RoleName.Parent)))
            {
                return true;
            }

            return false;
        }

        public async Task<List<User>> GetAllUserByRoles(params string[] roles)
        {
            var users = new List<User>();
            foreach (var role in roles)
            {
                var us = (await _appUserManager.GetUsersInRoleAsync(role)).ToList();
                users = users.Union(us).ToList();
            }

            return users.ToList();

        }

        public async Task<List<string>> GetRoleUser(User user)
        {
            return (await _appUserManager.GetRolesAsync(user)).ToList();
        }

        public async Task<bool> CheckPasswordAsync(User user, string password)
        {
            return await _appUserManager.CheckPasswordAsync(user, password);
        }

        public async Task<User> GetUserByRefreshToken(string token)
        {
            return await _unitOfWork.UserRepository.Get(u => u.RefreshTokens.Any(t => t.Token == token), "RefreshTokens");
        }
    }
}
