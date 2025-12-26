using System.Collections.Generic;
using System.Text.Json.Serialization;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;

namespace UniversityManagement.Models.Common
{

    public class ResultModel
    {
        public bool Success { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public object Result { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Message { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Code { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string RedirectUrl { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public Dictionary<string, string> ErrorMsg { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public byte[] Bytes { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool? IsPromo { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Amount { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string Hotline { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public decimal AmountFee { get; set; }

        //Phí BH không VAT
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public decimal AmountFeeWithoutVAT { get; set; }
        public decimal FeeAmountAdditional { get; set; }
        public decimal FeeAmountAdditionalVAT { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string AmountFeeWithoutVATString { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string PromoCode { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string AssetSeatName { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string AssetUsingName { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string TargetUsing { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string CarType { get; set; }
       
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int OrderId { get; set; }
	}

    //Rename
    public class APIResultModel
    {
        public APIResultModel()
        {
        }
        public APIResultModel(string errorCode, string errorMessage)
        {
            ErrorCode = errorCode;
            ErrorDesc = errorMessage;
        }
        public APIResultModel(ErrorMessage errorMessage, string phoneNumber, string transId, string clientTrace)
        {
            ErrorDesc = errorMessage.GetDisplayName();
            ErrorCode = errorMessage.ToString();
            PhoneNumber = phoneNumber;
            TransId = transId;
            ClientTrace = clientTrace;
        }

        public APIResultModel(ErrorMessage errorMessage, string errorDesc, string phoneNumber, string transId, string clientTrace)
        {
            ErrorDesc = errorDesc;
            ErrorCode = errorMessage.ToString();
            PhoneNumber = phoneNumber;
            TransId = transId;
            ClientTrace = clientTrace;
        }

        public APIResultModel(string errorCode, string errorDesc, string phoneNumber, string transId, string clientTrace, object result)
        {
            Result = result;
            ErrorCode = errorCode;
            ErrorDesc = errorDesc;
            TransId = transId;
            ClientTrace = clientTrace;
            PhoneNumber = phoneNumber;
        }

        public APIResultModel(string errorCode, string errorDesc, string phoneNumber, string clientTrace)
        {
            ErrorCode = errorCode;
            ErrorDesc = errorDesc;
            ClientTrace = clientTrace;
            PhoneNumber = phoneNumber;
        }

        public APIResultModel(string errorCode, string errorDesc, string contractNo, string contractCode, string clientTrace)
        {
            ErrorCode = errorCode;
            ErrorDesc = errorDesc;
            ClientTrace = clientTrace;
            ContractNo = contractNo;
            ContractCode = contractCode;
        }

        public APIResultModel(string errorCode, string errorDesc, string phoneNumber, string idNumber, string productCode, string clientTrace)
        {
            ErrorCode = errorCode;
            ErrorDesc = errorDesc;
            ClientTrace = clientTrace;
            PhoneNumber = phoneNumber;
            IdNumber = idNumber;
            ProductCode = productCode;
        }

        public string PhoneNumber { get; set; }
        public string ErrorDesc { get; set; }
        public string ErrorCode { get; set; }
        public object Result { get; set; }
        public string TransId { get; set; }
        public string ClientTrace { get; set; }
        public string ContractNo { get; set; }
        public string ContractCode { get; set; }
        public string ProductCode { get; set; }
        public string IdNumber { get; set; }
        public string SubscriptionType { get; set; }
        public string PolicyCode { get; set; }
        public int OrderId { get; set; }
        public string ActivePolicyCodes { get; set; }
    }

    public class IndemnityResultModel
    {
        public IndemnityResultModel()
        {
        }
        public IndemnityResultModel(string errorDesc, ErrorMessage errorCode, string resMessage)
        {
            ErrorDesc = errorDesc;
            ErrorCode = errorCode.ToString();
            ResMessage = resMessage;
        }

        public IndemnityResultModel(string errorDesc, string errorCode, string resMessage)
        {
            ErrorDesc = errorDesc;
            ErrorCode = errorCode.ToString();
            ResMessage = resMessage;
        }

        public string ErrorDesc { get; set; }
        public string ErrorCode { get; set; }
        public string ResMessage { get; set; }
        public object Data { get; set; }
    }

    public class ResultJsonValidation
    {
        public ResultJsonValidation()
        {
            ErrorList = new List<string>();
        }

        public List<string> ErrorList { get; set; }

        public string JsonResult { get; set; }
    }

    public class FileReturnModel
    {
        public FileReturnModel(byte[] bytes, string contentType, string fileName)
        {
            Bytes = bytes;
            ContentType = contentType;
            FileName = fileName;
        }
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
  
}
