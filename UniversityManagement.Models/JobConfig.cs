namespace UniversityManagement.Models
{
    public class JobConfig
    {
        public bool PostArticlePending { get; set; }
        public bool RateCharge { get; set; }
        public bool AutoRenewal { get; set; }
        public bool QueryPaymentTransaction { get { return true; } set { } }
		public bool QueryRefundTransaction { get { return true; } set { } }
		public bool CheckCampaign { get; set; }
        public bool ForControlMBInApp { get { return true; } set { } }
		public bool ExpiredPolicies { get { return true; } set { } }
		public bool HandlePromotion { get { return true; } set { } }
		public bool ExportPoliciesExtendBaoLong { get { return true; } set { } }
		public bool AutoRenewBASK { get; set; }
		public bool SendZNSVinNet { get; set; }
		public bool RemindRenewBASK { get; set; }
		public bool CreatePolicyByImportFile { get; set; }
		public bool CreateOrderByImportFile { get; set; }
		public bool CrawDataBI { get; set; }
	}
}
