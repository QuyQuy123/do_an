using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using UniversityManagement.Common.Data.Repositories;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories.Generic;

namespace UniversityManagement.Data.Repositories
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer InitBasicInfo(Customer customer);
    }

    public class CustomerRepository : GenericPersistentTrackedRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(DbContext dbContext, IHttpContextAccessor httpContextAccessor) : base(dbContext, httpContextAccessor)
        {

        }

        public Customer InitBasicInfo(Customer customer)
        {
            var newCustomer = customer;
            newCustomer.CreatedDate = DateTime.Now;
            newCustomer.CreatedBy = CurrentUser;
            newCustomer.LastUpdatedDate = DateTime.Now;
            newCustomer.LastUpdatedBy = CurrentUser;
            return newCustomer;
        }
    }
}
