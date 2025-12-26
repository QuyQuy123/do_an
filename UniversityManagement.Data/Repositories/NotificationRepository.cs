using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {

    }

    public class NotificationRepository : GenericPersistentTrackedRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {
            
        }

        public Notification InitBasicInfo(Notification contactModel)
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
