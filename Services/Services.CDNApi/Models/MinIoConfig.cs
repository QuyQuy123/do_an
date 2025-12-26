namespace Services.CDNApi.Models
{
    public class MinIoConfig
    {
        public string Endpoint { get; set; }
        public string EndpointPremisionReadUrl { get; set; }
        public string EndpointUserReadUrl { get; set; }
        public string EndpointPublicReadUrl { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public bool Secure { get; set; }
        public string PublicBucket { get; set; }
        public string PrivateBucket { get; set; }
        public string UserBucket { get; set; }
        public string Region { get; set; }
		public string PublicBucketFileType { get; set; }
		public List<string> ListPublicBucketFileType
		{
			get
			{
				if (!string.IsNullOrEmpty(this.PublicBucketFileType))
				{
					return this.PublicBucketFileType.ToLower().Split(',').Select(c => c.Trim()).ToList();
				}
				return new List<string>();
			}
			set { }
		}
		public double PublicBucketFileSizeInMb { get; set; }
		public string PrivateBucketFileType { get; set; }
		public List<string> ListPrivateBucketFileType
		{
			get
			{
				if (!string.IsNullOrEmpty(this.PrivateBucketFileType))
				{
					return this.PrivateBucketFileType.ToLower().Split(',').Select(c => c.Trim()).ToList();
				}
				return new List<string>();
			}
			set { }
		}
		public double PrivateBucketFileSizeInMb { get; set; }
		public string UserBucketFileType { get; set; }
		public List<string> ListUserBucketFileType
		{
			get
			{
				if (!string.IsNullOrEmpty(this.UserBucketFileType))
				{
					return this.UserBucketFileType.ToLower().Split(',').Select(c => c.Trim()).ToList();
				}
				return new List<string>();
			}
			set { }
		}
		public double UserBucketFileSizeInMb { get; set; }
	}
}
