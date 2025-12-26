using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface ILunchRegistrationRepository : IRepository<LunchRegistration>
    {

    }

    public class LunchRegistrationRepository : GenericPersistentTrackedRepository<LunchRegistration>, ILunchRegistrationRepository
    {
        public LunchRegistrationRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {
            
        }

        public LunchRegistration InitBasicInfo(LunchRegistration contactModel)
        {
            var newContact = contactModel;
            contactModel.CreatedDate = DateTime.Now;
            contactModel.CreatedBy = CurrentUser;
            contactModel.LastUpdatedDate = DateTime.Now;
            contactModel.LastUpdatedBy = CurrentUser;
            return newContact;
        }
    }
}
