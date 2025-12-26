using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using UniversityManagement.Business;
using UniversityManagement.Business.Common;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Infrastructure.Services.Logging;
using UniversityManagement.Models;
using UniversityManagement.Models.DTOs.Admin.Authorize;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;
using static UniversityManagement.Common.PermissionClaims;

namespace UniversityManagement.Services.Services
{
	public interface IRoleService
	{
		Task<BaseResponse> CreateRoleAsync(RoleModel roleModel, List<string> claims, List<string> userNames);
		Task<PagingResultDto<RoleAdminDto>> SearchRolesAsync(bool? active, string keyword, int pageIndex, int pageSize);
		Task<BaseResponseNew<List<Claim>>> GetClaimsByRoleName(string roleName);
		Task<BaseResponseNew<RoleModel>> GetRoleByIdAsync(string roleId);
		Task<BaseResponse> UpdateRoleAsync(RoleModel roleModel, List<string> claims, List<string> userNames);
		Task<BaseResponse> ChangeRoleStatus(Guid id, bool status);
		Task<BaseResponse> GetClaims(UserModel currentUser);

		Task<BaseResponse> GetClaimForSideBar(UserModel currentUser);
		Task<BaseResponseNew<List<UserModel>>> GetUsersByRoleAsync(string role);
		Task<BaseResponse> UpdateUsersInRoleAsync(SetRoleViewModel model);
	}

	public class RoleService : IRoleService
	{
		private readonly IMapper _mapper;
		private readonly RoleManager<Role> _appRoleManager;
		private readonly IUserManager _userManager;
		private readonly UserManager<User> _appUserManager;
		private readonly IUnitOfWork _unitOfWork;
		//private readonly ILogger //_logger = Log.ForContext<RoleService>();

		public RoleService(IMapper mapper, IUserManager userManager, RoleManager<Role> appRoleManager, UserManager<User> appUserManager, IUnitOfWork unitOfWork)
		{
			_mapper = mapper;
			_userManager = userManager;
			_appRoleManager = appRoleManager;
			_appUserManager = appUserManager;
			_unitOfWork = unitOfWork;
		}

		/// <summary>
		/// Create new role
		/// </summary>
		/// <param name="roleModel">The role</param>
		/// <param name="claims">The claims</param>
		/// <param name="users">The users</param>
		/// <returns>Is Success</returns>
		public async Task<BaseResponse> CreateRoleAsync(RoleModel roleModel, List<string> claims, List<string> userNames)
		{
			try
			{
				var roleExist = await _appRoleManager.RoleExistsAsync(roleModel.Name);
				if (roleExist && !string.IsNullOrWhiteSpace(roleModel.Name)) return BaseResponse.Ok(Messages.RoleExist, false);

				var user = await _userManager.GetCurrentUser();
				if (user == null) return BaseResponse.Ok(Messages.UserNotLogin, false);

				roleModel = InitRoleModel(roleModel, user);
				var role = _mapper.Map<Role>(roleModel);

				var result = await _appRoleManager.CreateAsync(role);

				if (result.Succeeded)
				{
					//Add claims to role
					if (claims != null)
					{
						foreach (var item in claims)
						{
							await _appRoleManager.AddClaimAsync(role, new Claim(ClaimTypesCustom.Permission, item));
						}
					}

					if (userNames != null)
					{
						//Set role to users
						foreach (var userInRole in userNames)
						{
							var userRole = await _appUserManager.FindByNameAsync(userInRole);
							await _appUserManager.AddToRoleAsync(userRole, roleModel.Name);
						}
					}
					return BaseResponse.Ok("Thêm quyền thành công", true);
				}
				return BaseResponse.Ok("Thêm quyền thất bại", false);
			}
			catch (Exception ex)
			{
				var claimString = string.Join(",", claims.ToArray());
				var userNameString = string.Join(",", userNames.ToArray());
				var errorObject = new { roleName = roleModel.Name, claims = claimString, userNames = userNameString };
				//_logger.Error("Create role failed: {@errorObject}, {@ex}", errorObject, ex);
				return BaseResponse.Ok("Thêm quyền thất bại", false);
			}
		}

		/// <summary>
		/// Search Role by keyword
		/// </summary>
		/// <param name="keyword">The keyword</param>
		/// <returns>List Roles</returns>
		public async Task<PagingResultDto<RoleAdminDto>> SearchRolesAsync(bool? active, string keyword, int pageIndex, int pageSize)
		{
			try
			{
				var defaultRole = new List<string> { RoleName.Admin };
				var data = (await _unitOfWork.RoleRepository.FindBy(x =>
					(
						(active == null || x.Active == active) &&
						(string.IsNullOrEmpty(keyword)
						|| x.Name != null && x.Name.ToLower().Contains(keyword)
						|| x.CreatedByName != null && x.CreatedByName.ToLower().Contains(keyword))
					)
					&& !defaultRole.Contains(x.Name)
					)).OrderByDescending(x => x.Active).ThenByDescending(x => x.LastUpdatedDate);
				return new PagingResultDto<RoleAdminDto>(data.Count(), data.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<RoleAdminDto>(h)).ToList());
			}
			catch (Exception ex)
			{
				var errorObject = new { keyword, pageIndex, pageSize };
				//_logger.Error(Messages.RoleSearchFail + "{@errorObject}, {@ex}", errorObject, ex);
				return null;
			}
		}

		/// <summary>
		/// Get role by role id
		/// </summary>
		/// <param name="roleId">The role id</param>
		/// <returns>Role</returns>
		public async Task<BaseResponseNew<RoleModel>> GetRoleByIdAsync(string roleId)
		{
			try
			{
				var role = await _appRoleManager.FindByIdAsync(roleId);
				return BaseResponseNew<RoleModel>.Success(_mapper.Map<RoleModel>(role));
			}
			catch (Exception ex)
			{
				var errorObject = new { roleId };
				//_logger.Error("Get role by id failed: {@errorObject}, {@ex}", errorObject, ex);
				return null;
			}
		}

		/// <summary>
		/// Get claims in role
		/// </summary>
		/// <param name="roleName">The role name</param>
		/// <returns>Claims</returns>
		public async Task<BaseResponseNew<List<Claim>>> GetClaimsByRoleName(string roleName)
		{
			try
			{
				var role = await _appRoleManager.FindByNameAsync(roleName);
				if (role == null) BaseResponseNew<List<Claim>>.FailedMessage(Messages.RoleNotExist);
				return BaseResponseNew<List<Claim>>.Success((await _appRoleManager.GetClaimsAsync(role)).ToList());
			}
			catch (Exception ex)
			{
				var errorObject = new { roleName };
				//_logger.Error("Get claim by role failed: {errorObject}, {@ex}", errorObject, ex);
				return null;
			}
		}

		/// <summary>
		/// Get select list roles
		/// </summary>
		/// <returns></returns>

		/// <summary>
		/// Update role
		/// </summary>
		/// <param name="roleModel">The role</param>
		/// <param name="claims">The claims</param>
		/// <param name="userName">The users</param>
		/// <returns></returns>
		public async Task<BaseResponse> UpdateRoleAsync(RoleModel roleModel, List<string> claims, List<string> userNames)
		{
			try
			{
				var existRole = await _appRoleManager.FindByNameAsync(roleModel.Name);
				var currentRole = await _appRoleManager.FindByIdAsync(roleModel.RoleId);
				var user = await _userManager.GetCurrentUser();

				if (existRole != null && existRole.Id != roleModel.RoleId) return BaseResponse.Ok(Messages.RoleExist, false);
				if (currentRole == null || user == null) return BaseResponse.Ok(Messages.RoleNotExist, false);

				currentRole = InitRoleInformations(roleModel, currentRole, user);

				await _appRoleManager.UpdateAsync(currentRole);
				await UpdateRoleClaims(claims, currentRole);
				await UpdateRoleUsersAsync(userNames, currentRole);
				return BaseResponse.Ok("Sửa quyền thành công", true);
			}

			catch (Exception ex)
			{
				var claimString = string.Join(",", claims.ToArray());
				var userNameString = string.Join(",", userNames.ToArray());
				var errorObject = new { roleName = roleModel.Name, claims = claimString, userNames = userNameString };
				Log.Error("Update role failed: {@errorObject}, {@ex}", errorObject, ex);
				return null;
			}
		}

		/// <summary>
		/// Update users in role
		/// </summary>
		/// <param name="roleName">The role name</param>
		/// <param name="userName">The users</param>
		/// <returns>Is Success</returns>

		/// <summary>
		/// Change status role
		/// </summary>
		/// <param name="roleName"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		public async Task<BaseResponse> ChangeRoleStatus(Guid id, bool status)
		{
			try
			{
				var role = await _appRoleManager.FindByIdAsync(id.ToString());
				if (role == null) return BaseResponse.Ok(Messages.RoleNotExist, false);

				var user = await _userManager.GetCurrentUser();
				if (user == null) return BaseResponse.Ok(Messages.UserNotLogin, false);

				role.LastUpdatedByName = user.FullName;
				role.LastUpdatedBy = user.UserName;
				role.LastUpdatedDate = DateTime.Now;
				role.Active = !role.Active;
				await _appRoleManager.UpdateAsync(role);
				return BaseResponse.Ok("Cập nhật trạng thái thành công", true);
			}
			catch (Exception ex)
			{
				var errorObject = new { id, status };
				//_logger.Error("Update role failed: errorObject-{@errorObject}, ex-{@ex}", errorObject, ex);
				return null;
			}
		}

		public async Task<BaseResponse> GetClaims(UserModel currentUser)
		{
			try
			{
				var claims = new List<SeedClaims>();

				var claimBySeller = new List<Claim>();

				var listTypes = typeof(PermissionClaims).GetNestedTypes().OrderBy(x => x.Name).Select(x => x.GetFields()).ToArray();
				for (int i = 0; i < listTypes.Count(); i++)
				{
					var type = typeof(PermissionClaims).GetNestedTypes().OrderBy(x => x.Name).ToArray()[i];
					var attributes = type.GetCustomAttributes(typeof(DescriptionAttribute), true);

					var claim = new SeedClaims()
					{
						Name = attributes.Count() > 0 ? ((DescriptionAttribute)attributes[0]).Description : type.Name,
						Items = listTypes[i].Where(x => true).Select(x => new ClaimItem()
						{
							Name = x.GetCustomAttributes(typeof(DescriptionAttribute), true).Count() > 0 ? ((DescriptionAttribute)x.GetCustomAttributes(typeof(DescriptionAttribute), true)[0]).Description : x.Name,
							Value = (string)x.GetValue(null)
						}).ToList()

					};
					if (claim?.Items?.Count() > 0)
						claims.Add(claim);
				}

				return BaseResponse.Ok(claims);
			}
			catch (Exception ex)
			{
				//_logger.Error("Get role clams failed: {@ex}", ex);
				return null;
			}

		}

		public async Task<BaseResponse> GetClaimForSideBar(UserModel currentUser)
		{
			try
			{
				var claims = new List<SeedClaims>();

				var listTypes = typeof(SideBarPermissionClaims).GetNestedTypes().Select(x => x.GetFields()).ToArray();
				for (int i = 0; i < listTypes.Count(); i++)
				{
					if (!currentUser.Claims.Any(x => x.Equals((string)listTypes[i].Where(x => true).FirstOrDefault().GetValue(null))))
						continue;

					var type = typeof(SideBarPermissionClaims).GetNestedTypes().ToArray()[i];
					var attributes = type.GetCustomAttributes(typeof(DescriptionAttribute), true);
					var claim = new SeedClaims()
					{
						Name = attributes.Count() > 0 ? ((DescriptionAttribute)attributes[0]).Description : type.Name,
						Items = listTypes[i].Where(x => true).Select(x => new ClaimItem()
						{
							Name = x.GetCustomAttributes(typeof(DescriptionAttribute), true).Count() > 0 ? ((DescriptionAttribute)x.GetCustomAttributes(typeof(DescriptionAttribute), true)[0]).Description : ((DescriptionAttribute)attributes[0]).Description,
							Value = (string)x.GetValue(null)
						}).ToList()

					};
					if (claim?.Items?.Count() > 0)
						claims.Add(claim);
				}
				return BaseResponse.Ok(claims);
			}
			catch (Exception ex)
			{
				//_logger.Error("Get role clams failed: {@ex}", ex);
				return null;
			}

		}

		public async Task<BaseResponseNew<List<UserModel>>> GetUsersByRoleAsync(string role)
		{
			try
			{
				var users = await _appUserManager.GetUsersInRoleAsync(role);
				var usersByRole = (_mapper.Map<IEnumerable<User>, IEnumerable<UserModel>>(users)).ToList();
				return BaseResponseNew<List<UserModel>>.Success(usersByRole);
			}
			catch (Exception ex)
			{
				var errorObject = new { role };
				//_logger.Error("Get users by role failed: {@ex}", ex);
				throw new ApplicationException(Messages.UserGetFail);
			}
		}

		public async Task<BaseResponse> UpdateUsersInRoleAsync(SetRoleViewModel model)
		{
			try
			{
				var existRole = await _appRoleManager.FindByNameAsync(model.RoleName);
				if (existRole == null) throw new ArgumentException(Messages.RoleNotExist);
				return await UpdateRoleUsersAsync(model.Users, existRole);
			}
			catch (Exception ex)
			{
				var userNameString = string.Join(",", model.Users.ToArray());
				var errorObject = new { model.RoleName, userNames = userNameString };
				//_logger.Error("Set role for users failed: errorObject-{@errorObject} ex-{@ex}", errorObject, ex);
				return null;
			}
		}


		#region private functions

		/// <summary>
		/// Init basic info role
		/// </summary>
		/// <param name="roleModel">The role</param>
		/// <param name="user">The user</param>
		/// <returns></returns>
		private RoleModel InitRoleModel(RoleModel roleModel, User user)
		{
			roleModel.CreatedDate = DateTime.Now;
			roleModel.CreatedBy = user.UserName;
			roleModel.CreatedByName = user.FullName;
			roleModel.LastUpdatedDate = DateTime.Now;
			roleModel.LastUpdatedByName = user.FullName;
			roleModel.LastUpdatedBy = user.UserName;
			roleModel.NormalizedName = roleModel.Name.ToLower();
			return roleModel;
		}

		/// <summary>
		/// Init basic role info
		/// </summary>
		/// <param name="roleModel">The new role</param>
		/// <param name="currentRole">The current role</param>
		/// <param name="user">The user</param>
		/// <returns>Updated role</returns>
		private static Role InitRoleInformations(RoleModel roleModel, Role currentRole, User user)
		{
			currentRole.Name = roleModel.Name;
			currentRole.NormalizedName = roleModel.Name.ToUpper();
			currentRole.Description = roleModel.Description;
			currentRole.Active = true;
			currentRole.LastUpdatedByName = user.FullName;
			currentRole.LastUpdatedBy = user.UserName;
			currentRole.LastUpdatedDate = DateTime.Now;
			return currentRole;
		}

		/// <summary>
		/// Update role claims
		/// </summary>
		/// <param name="claims">The claims</param>
		/// <param name="role">The role</param>
		private async Task UpdateRoleClaims(List<string> claims, Role role)
		{
			if (claims != null)
			{
				var currentClaims = (await GetClaimsByRoleName(role.Name)).Data.Select(x => x.Value).ToList();
				var addClaims = claims.Except(currentClaims);
				var removeClaims = currentClaims.Except(claims);

				//Add claims
				foreach (var newClaim in addClaims)
				{
					await _appRoleManager.AddClaimAsync(role, new Claim(ClaimTypesCustom.Permission, newClaim));
				}

				//Remove claims
				foreach (var oldClaim in removeClaims.Where(x => !x.Contains(PermissionClaims.UserClaims.UserManager))) //Only admin role had claim user manager, set in file startup.cs
				{
					await _appRoleManager.RemoveClaimAsync(role, new Claim(ClaimTypesCustom.Permission, oldClaim));
				}
			}
		}

		/// <summary>
		/// Update role users
		/// </summary>
		/// <param name="users">The users</param>
		/// <param name="role">The role</param>
		private async Task<BaseResponse> UpdateRoleUsersAsync(List<string> users, Role role)
		{
			if (users != null)
			{
				var currentUsers = (await _appUserManager.GetUsersInRoleAsync(role.Name)).Select(x => x.UserName).ToList();
				var addUsers = users.Except(currentUsers);
				var removeUsers = currentUsers.Except(users);

				//Add users
				foreach (var newUser in addUsers)
				{
					var user = await _appUserManager.FindByNameAsync(newUser);
					await _appUserManager.AddToRoleAsync(user, role.Name);
				}

				//Remove users
				foreach (var oldClaim in removeUsers)
				{
					var user = await _appUserManager.FindByNameAsync(oldClaim);
					await _appUserManager.RemoveFromRoleAsync(user, role.Name);
				}
				return BaseResponse.Ok("Thêm người dùng vào role thành công", true);
			}
			return BaseResponse.Ok("Không có user để thêm vào role", false);
		}

		#endregion
	}
}