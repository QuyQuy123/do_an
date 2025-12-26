using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Business
{
    public interface IRoleManager
    {
        Task<Role> GetByNameAsync(string roleName);
        Task<IQueryable<Role>> FilterRolesAsync(string keyword);
        Task<IEnumerable<Claim>> GetClaimsByRoleAsync(Role role);
        Task<IEnumerable<Claim>> GetClaimsByRoleName(string roleName);
        Task<Role> GetByIdAsync(string roleId);
    }
    public class RoleManager : IRoleManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<Role> _appRoleManager;

        public RoleManager(IUnitOfWork unitOfWork, RoleManager<Role> appRoleManager)
        {
            _unitOfWork = unitOfWork;
            _appRoleManager = appRoleManager;
        }

        /// <summary>
        /// Filter role by search keyword
        /// </summary>
        /// <param name="keyword">The search keyword</param>
        /// <returns>List roles</returns>
        public async Task<IQueryable<Role>> FilterRolesAsync(string keyword)
        {
            var defaultRole = new List<string> { RoleName.Admin };
            var roles = (await _unitOfWork.RoleRepository.FindBy(x =>
                (
                    string.IsNullOrEmpty(keyword)
                    || x.Name != null && x.Name.ToLower().Contains(keyword)
                    || x.CreatedByName != null && x.CreatedByName.ToLower().Contains(keyword)
                )
                && !defaultRole.Contains(x.Name)
                )).OrderByDescending(x => x.Active).ThenByDescending(x => x.LastUpdatedDate);
            return roles;
        }

        /// <summary>
        /// Find role by name
        /// </summary>
        /// <param name="roleName">The role name</param>
        /// <returns>Role</returns>
        public async Task<Role> GetByNameAsync(string roleName)
        {
            return await _appRoleManager.FindByNameAsync(roleName);
        }

        /// <summary>
        /// Get role by id
        /// </summary>
        /// <param name="roleId">The role id</param>
        /// <returns>Role</returns>
        public async Task<Role> GetByIdAsync(string roleId)
        {
            return await _appRoleManager.FindByIdAsync(roleId);
        }

        /// <summary>
        /// Get Claim by role
        /// </summary>
        /// <param name="role">The role</param>
        /// <returns>Claims</returns>
        public async Task<IEnumerable<Claim>> GetClaimsByRoleAsync(Role role)
        {
            return await _appRoleManager.GetClaimsAsync(role);
        }

        /// <summary>
        /// Get clams by role name 
        /// </summary>
        /// <param name="roleName">The role name</param>
        /// <returns>List claims</returns>
        public async Task<IEnumerable<Claim>> GetClaimsByRoleName(string roleName)
        {
            try
            {
                var role = await _appRoleManager.FindByNameAsync(roleName);
                if (role == null) throw new Exception(Messages.RoleNotExist);
                return await _appRoleManager.GetClaimsAsync(role);
            }
            catch (Exception ex)
            {
                throw new Exception(Messages.RoleGetFail);
            }
        }
    }
}
