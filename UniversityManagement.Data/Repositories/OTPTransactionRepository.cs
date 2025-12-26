using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface IOTPTransactionRepository : IRepository<OTPTransaction>
    {
        OTPTransaction InitBasicInfo(OTPTransaction model);
    }

    public class OTPTransactionRepository : GenericPersistentTrackedRepository<OTPTransaction>, IOTPTransactionRepository
    {
        public OTPTransactionRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {

        }
        public OTPTransaction InitBasicInfo(OTPTransaction model)
        {
            var entityModel = model;
            entityModel.CreatedDate = DateTime.Now;
            entityModel.CreatedBy = CurrentUser;
            entityModel.LastUpdatedDate = DateTime.Now;
            entityModel.LastUpdatedBy = CurrentUser;
            return entityModel;
        }
    }
}
