using System;
using System.Collections.Generic;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models
{
    public interface ICustomerModel
    {
        Guid Id { get; set; }
        int CustomerCode { get; set; }
        string UserId { get; set; }
        User User { get; set; }
        string AvatarPath { get; set; }
    }
    public class CustomerModel : ICustomerModel
    {
        public Guid Id { get; set; }
        public int CustomerCode { get; set; }
        public string UserId { get; set; }
        
        public User User { get; set; }

        public string AvatarPath { get; set; }
    }
    public class CustomerFamilyAPI
    {
        public string FullName { get; set; }
        public string BOD { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string IdNumber { get; set; }
        public string Address { get; set; }
        public string Relationship { get; set; }
    }
    public class PolicyAPI
    {
        public string PolicyCode { get; set; }
        public string ProductName { get; set; }
        public string ProductPackName { get; set; }
        public string EffectiveDate { get; set; }
        public string CycleType { get; set; }
        public string FeeAmount { get; set; }
        public string Status { get; set; }
    }
    public class IndemnityRequestAPI
    {
        public string PolicyCode { get; set; }
        public string IndemnityCode { get; set; }
        public string Status { get; set; }
        public string Amount { get; set; }
    }
    public class OderPendingAPI
    {
        public string ProductName { get; set; }
        public string ProductPackName { get; set; }
        public string BuyDate { get; set; }
        public string CycleType { get; set; }
        public string FeeAmount { get; set; }
        public string Status { get; set; }
        public int OrderId { get; set; }
    }

}