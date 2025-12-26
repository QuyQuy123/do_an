using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        User InitBasicInfo(User user);
    }
    public class UserRepository : GenericPersistentTrackedRepository<User>, IUserRepository
    {
        public UserRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {
        }

        public User InitBasicInfo(User user)
        {
            var newUser = user;
            newUser.FullName = user.FullName;   
            newUser.CreatedDate = DateTime.Now;
            newUser.CreatedBy = CurrentUser;
            newUser.LastUpdatedDate = DateTime.Now;
            newUser.LastUpdatedBy = CurrentUser;
            newUser.IsCancelled = false;
            //if (string.IsNullOrWhiteSpace(newUser.IdNumber)) newUser.IdNumber = Default.IdNumber;
            return newUser;
        }
    }
}
