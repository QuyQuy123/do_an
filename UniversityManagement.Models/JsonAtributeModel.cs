using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    #region PTI
    public class PTIMotorJsonAttribute
    {
        [JsonProperty("motorInfo")]
        public MotorInfo MotorInfo { get; set; }
        [JsonProperty("ownerAddress")]
        public OwnerInfo OwnerInfo { get; set; }
    }

    public class MotorInfo
    {
        [JsonProperty("asset_numberplate")]
        public string AssetNumberPlate { get; set; }
    }

    public class OwnerInfo
    {
        [JsonProperty("owner_fullname")]
        public string OwnerFullName { get; set; }
        [JsonProperty("city_id")]
        public string CityId { get; set; }
        [JsonProperty("district_id")]
        public string DistrictId { get; set; }
        [JsonProperty("ward_id")]
        public string WardId { get; set; }
        [JsonProperty("address")]
        public string Address { get; set; }
    }


    public class PtiCarJsonAttributeModel
    {
        [JsonProperty("XacNhanCarBodyPTI")]
        public string Confirm { get; set; }
        [JsonProperty("thông_tin_đăng_ký_xe")]
        public CarNumberRegister CarNumberRegister { get; set; }
        [JsonProperty("thông_tin_chủ_xe")]
        public CarOwnerInfo CarOwnerInfo { get; set; }
    }

    public class CarNumberRegister
    {
        [JsonProperty("BHOTCARNUMBERPLATE")]
        public string CarNumber { get; set; }
    }

    public class CarOwnerInfo
    {
        [JsonProperty("fullName")]
        public string FullName { get; set; }
        [JsonProperty("idNumber")]
        public string IdNumber { get; set; }
        [JsonProperty("address")]
        public string Address { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class VTHJsonAttributeModel
    {
        [JsonProperty("healthUwCheck")]
        public string healthUwCheck { get; set; }   
        public Insureds Insureds { get; set; }
    }

    public class Insureds
    {
        [JsonProperty("isFullName")]
        public string FullName { get; set; }
        [JsonProperty("isEmail")]
        public string Email { get; set; }
        [JsonProperty("isBirthOfDate")]
        public string BirthOfDay { get; set; }
        [JsonProperty("isPrivatecode")]
        public string PrivateCode { get; set; }
        [JsonProperty("isGender")]
        public string Gender { get; set; }
        [JsonProperty("isAddress")]
        public string Address { get; set; }
        [JsonProperty("isIdNumber")]
        public string IdNumber { get; set; }
    }
    #endregion

    #region  BAO LONG
    public class BaoLongBTAJsonAttributeModel
    {
        public Insureds Insureds { get; set; }
    }

    public class BaoLongCarJsonAttribute
    {
        [JsonProperty("confirmMotor")]
        public bool Confirm { get; set; }
        [JsonProperty("motorInfo")]
        public MotorInfoBaoLong MotorInfo { get; set; }
        [JsonProperty("ownerInfo")]
        public OwnerInfoBaoLong OwnerInfo { get; set; }
        [JsonProperty("ownerAddress")]
        public OwnerAddress OwnerAddress { get; set; }
    }

    public class MotorInfoBaoLong
    {
        [JsonProperty("asset_numberplate")]
        public string NumberPlate { get; set; }

    }

    public class OwnerInfoBaoLong
    {
        [JsonProperty("owner_fullname")]
        public string FullName { get; set; }
    }

    public class OwnerAddress
    {
        [JsonProperty("address")]
        public string Address { get; set; }
        [JsonProperty("city_id")]
        public string CityId { get; set; }
        [JsonProperty("district_id")]
        public string DistrictId { get; set; }
        [JsonProperty("ward_id")]
        public string WardId { get; set; }
    }
    #endregion

    #region BAO VIET
    public class ATSKBaoVietJsonAttribute
    {
        [JsonProperty("question1")]
        public string Question1 { get; set; }
        [JsonProperty("question2")]
        public string Question2 { get; set; }
        [JsonProperty("question3")]
        public string Question3 { get; set; }
        [JsonProperty("insureds")]
        public Insureds Insureds { get; set; }
    }

    #endregion

    #region VNI

    public class VNICarJsonAttribute
    {
        [JsonProperty("OwnerInfo")]
        public OwnerInfoVNI OwnerInfo { get; set; }
        [JsonProperty("ownerAddress")]
        public OwnerAddressVNI OwnerAddress { get; set; }
    }

    public class OwnerInfoVNI
    {
        [JsonProperty("ownerFullname")]
        public string FullName { get; set; }
        [JsonProperty("ownerIdNumber")]
        public string IdNumber { get; set; }
    }

    public class OwnerAddressVNI
    {
        [JsonProperty("ownerCity")]
        public string City { get; set; }
        [JsonProperty("ownerProvince")]
        public string Province { get; set; }
        [JsonProperty("ownerWard")]
        public string Ward { get; set; }
        [JsonProperty("ownerAddressDetail")]
        public string AddressDetail { get; set; }
    }
    #endregion


    #region PVI
    public class PVICarJsonAttribute
    {
        [JsonProperty("CarInfo")]
        public CarInfoPVI CarInfo { get; set; }
    }

    public class CarInfoPVI
    {
        [JsonProperty("owner_fullname")]
        public string FullName { get; set; }
        [JsonProperty("asset_numberplate")]
        public string NumberPlate { get; set; }
        [JsonProperty("city_id")]
        public string City { get; set; }
    }

    #endregion


    #region MIC
    public class MICCarJsonAttribute
    {
        [JsonProperty("CarInfo")]
        public CarInfoMIC CarInfo { get; set; }

        [JsonProperty("OwnerInfo")]
        public OwnerInfoMic OwnerInfo { get; set; }
    }

    public class CarInfoMIC
    {
        [JsonProperty("assetNumberplate")]
        public string Numberplate { get; set; }
        [JsonProperty("assetAutomakers")]
        public string Automakers { get; set; }
        [JsonProperty("assetBrand")]
        public string Brand { get; set; }
        [JsonProperty("yearManufacture")]
        public string yearManufacture { get; set; }
    }

    public class OwnerInfoMic
    {
        [JsonProperty("ownerFullname")]
        public string FullName { get; set; }
        [JsonProperty("ownerAddress")]
        public string Address { get; set; }

    }


    #endregion
}
