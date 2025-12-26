using System;

namespace UniversityManagement.Models.DTOs.Client.Promo
{
    public class PromoDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ShortTitle { get; set; }
        public string ShortDescription { get; set; }
        public string PromoCode { get; set; }
        public bool Active { get; set; }
        public string ImageAvatarUrl { get; set; }
        public string ImageBannerUrl { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int TotalPoint { get; set; }
        public int VoucherExpireDay { get; set; }
        public string TargetPage { get; set; }
        public string Tag { get; set; }
        //public PromoDetailModel() { }
        //public PromoDetailModel(Promotion x, PurchaseMethod purchaseMethod, List<StoredFile> storeFiles, List<PromoCode> promoCodesByUser)
        //{
        //    Id = x.Id;
        //    Name = x.Name;
        //    ShortDescription = x.ShortDescription;
        //    ShortTitle = x.ShortTitle;
        //    TotalPoint = x.TotalPoint;
        //    TargetPage = x.TargetPage;
        //    PromoCode = promoCodesByUser != null && promoCodesByUser.Where(u => u.PromotionId == x.Id).Any() ? promoCodesByUser.Where(u => u.PromotionId == x.Id).FirstOrDefault().Code : "";
        //    Active = x.PromoPurchaseMethods.Any(t => t.PurchaseMethod == purchaseMethod);
        //    BannerUrl = storeFiles.FirstOrDefault(t => t.EntityId == x.Id.ToString() && t.Purpose == FilePurpose.Banner)?.FileName ?? "";
        //    AvatarUrl = storeFiles.FirstOrDefault(t => t.EntityId == x.Id.ToString() && t.Purpose == FilePurpose.Avatar)?.FileName ?? "";
        //    VoucherExpireDay = x.VoucherExpireDay;
        //    StartDate = x.StartDate;
        //    EndDate = x.EndDate;
        //}
    }
}
