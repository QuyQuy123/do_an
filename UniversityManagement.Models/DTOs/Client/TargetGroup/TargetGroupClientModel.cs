using System;

public class ProductByTargetClientModel
    {
        public TargetGroupClientModel targetGroupModel { get; set; }
        public BaseResult<ProductsByTargetClientModel> productsByTarget { get; set; }
    }

    public class ProductsByTargetClientModel
    {
        public Guid Id { get; set; }
        public string CyclePrice { get; set; }
        public bool IsComingSoon { get; set; }
        public string Name { get; set; }
        public string ProductAvatar { get; set; }
        public string ProductBanner { get; set; }
        public string ProviderAvatar { get; set; }
        public string ShortDescription { get; set; }
    }

    public class TargetGroupClientModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SrcBanner { get; set; }
        public int? Index { get; set; }
    }

