using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface IStudentClassRepository : IRepository<StudentClass>
    {

    }

    public class StudentClassRepository : GenericPersistentTrackedRepository<StudentClass>, IStudentClassRepository
    {
        public StudentClassRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {

        }

        public StudentClass InitBasicInfo(StudentClass contactModel)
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
