using Hangfire;
using Viettin.CBH.Common;
using Viettin.CBH.Services.Jobs;

namespace Viettin.CBH.Start
{
	public static class HangfireJobScheduler
    {
        public static void ScheduleRecurringJobs()
        {
            var option = new RecurringJobOptions()
            {
                TimeZone = TimeZoneInfo.Local,
            };
            RecurringJob.AddOrUpdate<HangfireJob>("Active/Deactive ngày đăng tin bài", s => s.CheckPostArticlePendingTask(), Cron.Daily(0), option);
            RecurringJob.AddOrUpdate<HangfireJob>("Active/Deactive ngày đăng tin bài", s => s.CheckPostArticlePendingTask(), Cron.Daily(0), option);
            RecurringJob.AddOrUpdate<HangfireJob>("Active/Deactive tỉ lệ phí", s => s.CheckRateChargeTask(), Cron.Daily(0), option);
            RecurringJob.AddOrUpdate<HangfireJob>("Active/Deactive campaign", s => s.CheckCampaignTask(), Cron.Daily(0), option);


            RecurringJob.AddOrUpdate<HangfireJob>("Truy vấn kết quả thanh toán qua App Mb", s => s.QueryPaymentTransactionsAppMB(), "*/5 * * * *", option);
            RecurringJob.AddOrUpdate<HangfireJob>("Truy vấn kết quả thanh toán qua CTT Mb", s => s.QueryPaymentTransactionsCTTMB(), "*/5 * * * *", option);
            RecurringJob.AddOrUpdate<HangfireJob>("Truy vấn kết quả yêu cầu hoàn tiền cho giao dịch thanh toán qua app MB", s => s.QueryRefundTransactions(PaymentMethodDeclared.MB), "*/20 * * * *", option);
            
            
            RecurringJob.AddOrUpdate<HangfireJob>("Xóa cache theo kỳ", s => s.ClearCachePartner(), Cron.Weekly(DayOfWeek.Monday, 1), option);
            RecurringJob.AddOrUpdate<HangfireJob>("Doi soat hang ngay MB", s => s.DailyReportForControlMBInApp(),  "30 9-23 * * *", option);
            RecurringJob.AddOrUpdate<HangfireJob>("Đổi trạng thái hợp đồng về hết hạn khi HĐ quá hiệu lực", s => s.ExpiredPolicies(), Cron.Daily(0), option);
			RecurringJob.AddOrUpdate<HangfireJob>("Xử lý giải phóng voucher", s => s.HandlePromotion(), "*/15 * * * *", option);
			RecurringJob.AddOrUpdate<HangfireJob>("Craw data", s => s.CrawDataBI(), Cron.Daily(0, 1), option);
			RecurringJob.AddOrUpdate<HangfireJob>("Nhắc hết hạn gói dịch vụ", s => s.RemindExpiredServicePack(), Cron.Daily(8, 1), option);
		}
    }
}
