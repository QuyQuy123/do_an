using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityManagement.Core.Attribute
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
	public class DailyJobLimitAttribute : JobFilterAttribute, IElectStateFilter
	{
		private readonly int _maxJobsPerDay;

		public DailyJobLimitAttribute(int maxJobsPerDay)
		{
			_maxJobsPerDay = maxJobsPerDay;
		}

		public void OnStateElection(ElectStateContext context)
		{
			var monitor = JobStorage.Current.GetMonitoringApi();

			//Lấy số lần job đã chạy theo ngày dựa trên jobId
			// Lấy số lượng job đã chạy
			var dailyJobCount = monitor.SucceededByDatesCount().FirstOrDefault(x => x.Key == DateTime.Today).Value;

			// Kiểm tra xem đã đạt đến số lượng job giới hạn chưa
			if (dailyJobCount > _maxJobsPerDay)
			{
				var recurringJobId = context?.BackgroundJob?.ParametersSnapshot.GetValueOrDefault("RecurringJobId");
				if (!string.IsNullOrEmpty(recurringJobId))
				{
					recurringJobId = recurringJobId.Replace("\"", "");
					//Cập nhật lại thời gian chạy job
					//RecurringJob.AddOrUpdate<HangfireJob>("Doi soat hang ngay MB", s => s.DailyReportForControlMBInApp(), "30 9-23 * * *");
				}
				context.CandidateState = new FailedState(new Exception($"Job {context.BackgroundJob.Job.Method.Name} đã chạy quá số lần cho phép,số lần đã chạy: {dailyJobCount}, số lần tối đa cấu hình: {_maxJobsPerDay}"));
			}
		}
	}
	public class DailyJobLimitExceededException : Exception
	{
		public int MaxJobsPerDay { get; }
		public string Message { get; set; }
		public DailyJobLimitExceededException(int maxJobsPerDay, string message) : base(message)
		{
			MaxJobsPerDay = maxJobsPerDay;
			Message = "Đã quá số lượng cho phét trong ngày";
		}
	}
}
