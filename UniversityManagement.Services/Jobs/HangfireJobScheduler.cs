using Hangfire;
using System;
using UniversityManagement.Common;
using UniversityManagement.Services.Jobs;

namespace UniversityManagement.Services
{
    public static class HangfireJobScheduler
    {
        public static void ScheduleRecurringJobs()
        {
            var option = new RecurringJobOptions()
            {
                TimeZone = TimeZoneInfo.Local,
            };
        }
    }
}
