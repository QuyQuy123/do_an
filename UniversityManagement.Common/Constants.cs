using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Math;
using System.Collections.Generic;

namespace UniversityManagement.Common
{
    public static class Constants
    {
      
        public static class ClaimTypesCustom
        {
            public const string Permission = "http://example.org/claims/permission";
        }
        public static class UserAvatarFolder
        {
            public const string Path = "\\assets\\images\\user\\";
        }
        public static class RequireUri
        {
            //All
            public static readonly string[] AllowAll = { "*" };
        }
     
        public static class ProductProviderConfig
        {
            public const string Path = "\\images\\Provider\\";
            public const string EntityName = "ProductProvider";
        }
        public static class ProductFileFolder
        {
            public const string Path = "\\files\\products\\";
        }
        
        public static class HttpMethod
        {
            public const string Post = "Post";
            public const string Get = "Get";
        }
       

        public static class SiteConfig
        {
            public const string Client = "Client";
            public const string CMS = "CMS";
        }
      
       
        public static class Database
        {
            public const string MainDBContext = "MainDBContext";
            public const string HangfireCmsDBContext = "HangfireCmsDBContext";
            public const string HangfireApiDBContext = "HangfireApiDBContext";
        }
        public static class ImageConfig
        {
            public const int ThumbMaxPixels = 150;
            public const string ThumbName = "thumb_";
        }
      
        public const string UploadPath = "\\images\\FileUpload\\";

        public static class PageList
        {
            public const string Size10 = "10";
            public const string Size20 = "20";
            public const string Size50 = "50";
            public const int Default = 20;
            public const int DefaultPC = 5;
            public const int DefaultIndemnityPC = 3;
        }

        public static class Cookies
        {
            public const string Device = "application_cookie";

        } 
            public static class OTP
        {
            public const int MaxCheck = 100;
            public const int MinNumber = 100000;
            public const int MaxNumber = 999999;
            public const long ExpSeconds = 300;
            public const long CheckedExpSeconds = 180;
            public const int CooldownSeconds = 30;
            public const int Cooldown1Minute = 60;
            public const int CooldownTest = 500;
            public const long ExpTest = 180;
        }



        public static class DateTimeFormat
        {
            public const string ShortDate = "dd/MM/yyyy";
        }

       


        public static class FileExtention
        {
            public const string Excel = "xlsx";
            public const string PDF = "pdf";
            public const string CSV = "csv";
            public const string PDFFileFormat = "application/pdf";
        }
        public static class RoleName
        {
            public const string SystemAdmin = "systemadmin";
            public const string Admin = "admin";
            public const string Teacher = "teacher";
            public const string Parent = "parent";
            public const string Student = "student";
            //public const string Customer = "isCustomer";
            //public const string Master = "isMaster";

        }
        public static class CachingEntityName
        {
            public static string User_AccessToken = "UserAccessTokens:{0}";
        }

        }
}

