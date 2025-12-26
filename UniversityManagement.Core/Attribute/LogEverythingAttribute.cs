using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.States;
using Hangfire.Storage;
using Serilog;
using System.Linq;
using UniversityManagement.Common;

namespace UniversityManagement.Core.Attribute
{
	public class LogEverythingAttribute : JobFilterAttribute, IClientFilter, IServerFilter, IElectStateFilter, IApplyStateFilter
	{
		readonly ILogger _logger = Log.ForContext<LogEverythingAttribute>();
		public LogEverythingAttribute()
		{

		}
		public void OnCreating(CreatingContext context)
		{
			_logger.Information(string.Format("Start job, Method: {0}, Name: {1}", context.Job.Method.Name, context.Parameters.FirstOrDefault(x => x.Key == "RecurringJobId").Value.ToString()));
		}
		public void OnCreated(CreatedContext context)
		{
			_logger.Information(string.Format("Job that is based on method: {0}, has been created with id: {1}, with name: {2}",
				context.Job.Method.Name,
				context.BackgroundJob?.Id,
				context.Parameters.FirstOrDefault(x => x.Key == "RecurringJobId").Value.ToString()));
		}

		public void OnPerforming(PerformingContext context)
		{
			_logger.Information(string.Format("Starting to perform job: {0}", context.BackgroundJob.Id));
		}

		public void OnPerformed(PerformedContext context)
		{
			_logger.Information(string.Format("Job '{0}' has been performed", context.BackgroundJob.Id));
		}

		public void OnStateElection(ElectStateContext context)
		{
			var deletedState = context.CandidateState as DeletedState;
			if (deletedState != null)
			{
				_logger.Warning(string.Format(
					"Job '{0}' has been deleted on '{1}'",
					context.BackgroundJob.Id,
					deletedState.DeletedAt.ToLocalTime()));
			}
			var failedState = context.CandidateState as FailedState;
			if (failedState != null)
			{
				_logger.Warning(string.Format(
					"Job '{0}' has been failed due to an exception '{1}'",
					context.BackgroundJob.Id,
					failedState.Exception));
			}
		}

		public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
			_logger.Warning(string.Format(
				"Job '{0}' state was changed from '{1}' to '{2}'",
				context.BackgroundJob.Id,
				context.OldStateName,
				context.NewState.Name));

			// job cũ được chạy lại thủ công
			if (context.OldStateName != null)
			{
				switch (context.OldStateName)
				{
					case "Succeeded":
						_logger.Warning(string.Format(
								"Job '{0}({1})' duoc chay lai chu dong tu danh sach job da chay thanh cong truoc do",
								context.BackgroundJob.Job.Method.Name,
								context.BackgroundJob.Id));
						break;
					case "Deleted":
						_logger.Warning(string.Format(
							   "Job '{0}({1})' duoc chay lai chu dong tu danh sach job bi xoa truoc do",
							   context.BackgroundJob.Job.Method.Name,
							   context.BackgroundJob.Id));
						break;
					case "Failed":
						_logger.Warning(string.Format(
							   "Job '{0}({1})' duoc chay lai chu dong tu danh sach job bi loi truoc do",
							   context.BackgroundJob.Job.Method.Name,
							   context.BackgroundJob.Id));
						break;
				}

			}
			// job được triggered từ recurring job
			if (context.NewState != null && context.NewState.Reason == "Triggered using recurring job manager")
			{
				_logger.Warning(string.Format(
				"Job '{0}({1})' duoc chay chu dong tu danh sach job cau hinh",
				context.BackgroundJob.Job.Method.Name,
				context.BackgroundJob.Id));

			}
			if (context.OldStateName == "Succeeded" && context.NewState != null && context.NewState.Name == "Succeeded")
			{
				_logger.Warning(string.Format(
						"Job '{0}({1})' gap van de",
						context.BackgroundJob.Job.Method.Name,
						context.BackgroundJob.Id));
				return;
			}

			// job được chạy mới từ hệ thống
			//if (context.OldStateName != null && context.OldStateName == "Triggered by recurring job scheduler")

		}

		public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
			_logger.Warning(string.Format(
				"Job '{0}' state '{1}' was unapplied.",
				context.BackgroundJob.Id,
				context.OldStateName));
		}
	}
}
