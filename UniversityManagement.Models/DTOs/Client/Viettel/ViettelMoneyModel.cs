using System.Text.Json.Serialization;

public class ViettelMoneyClientModel
    {
        public string merchant_msisdn { get; set; }
        public string cust_msisdn { get; set; }
        public string error_code { get; set; }
        public string merchant_code { get; set; }
        public string order_id { get; set; }
        public string vt_transaction_id { get; set; }
        public string type { get; set; }
        public string daily_amount_limit { get; set; }
        public string trans_amount_limit { get; set; }
        public string trans_amount { get; set; }
        [JsonIgnore]
        public string token { get; set; }
        public string billcode { get; set; }
        public string payment_status { get; set; }
        [JsonIgnore]
        public string check_sum { get; set; }
        public string money_source { get; set; }
    }

