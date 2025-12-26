using Hangfire;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Infrastructure.Services;
using UniversityManagement.Infrastructure.Services.Logging;
using UniversityManagement.Models;

namespace UniversityManagement.Services.Jobs
{
    public class HangfireJob
    {
        public static JobConfig _jobConfig;
        readonly LoggerService<HangfireJob> _logger;
        public HangfireJob(
                           IConfiguration configuration
                            )
        {
            _jobConfig = configuration.GetSection("JobConfig").Get<JobConfig>();
            _logger = new LoggerService<HangfireJob>();
        }

    }
}
