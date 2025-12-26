using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface IHomeworkRepository : IRepository<Homework>
    {

    }

    public class HomeworkRepository : GenericPersistentTrackedRepository<Homework>, IHomeworkRepository
    {
        public HomeworkRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {
            
        }

        public Homework InitBasicInfo(Homework contactModel)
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
