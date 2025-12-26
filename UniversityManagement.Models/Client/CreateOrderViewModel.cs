using System;
using System.ComponentModel.DataAnnotations;
using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.Client
{
    [ValidateSQLInjectionValue]
    public class CreateOrderViewModel
    {
        [Required(ErrorMessage = "ProductPackDetailId không được để trống.")]
        public Guid ProductPackDetailId { get; set; }
        public string JsonAttribute { get; set; }
        public string JsonAttributeDisplay { get; set; }

        [Required(ErrorMessage = "EffectiveDate không được để trống.")]
        public string EffectiveDate { get; set; }
        public string ExpiredDate { get; set; }
        public int? CampaignCode { get; set; }
        public string BeneficiaryId { get; set; }
        public string AssetUsing { get; set; }
        public string AssetSeat { get; set; }
        public string Tonnage { get; set; }
        public string TargetUsing { get; set; }
        public string CarType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string From { get; set; }
        public string FromDate { get; set; }
        public string To { get; set; }
        public string ToDate { get; set; }
        public string Pack { get; set; }
        public string ChassisNumber { get; set; }
        public string EngineNumber { get; set; }
        public string FirstRegistrationYear { get; set; }
        public long? CarValueForReference { get; set; }
        public string NumberPlate { get; set; }
        public string ReferralCode { get; set; }
        public int? OrderId { get; set; }
        public string AdditionalTerms { get; set; }
    }
}
