using Microsoft.Extensions.Logging;
using NLog;
using NLog.Web;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UniversityManagement.Common;

namespace UniversityManagement.Infrastructure.Services.Logging
{

    public class LoggerService<T>
    {
        private Logger _nlog = NLogBuilder.ConfigureNLog("nlog.config").GetLogger(typeof(T).FullName);
        object prop { get; set; }



        public void Log(LogSeverity severity, string message, Dictionary<string, string> objectInfor = null, Exception ex = null, [CallerMemberName] string memberName = "")
        {
            prop = new { ActionName = memberName };
            switch (severity)
            {
                case LogSeverity.Info:
                    Info(message, objectInfor);
                    break;
                case LogSeverity.Fatal:
                case LogSeverity.Error:
                case LogSeverity.Trace:
                    Error1(message, objectInfor, ex);
                    break;
                case LogSeverity.Warn:
                case LogSeverity.Debug:
                    Warn(message, objectInfor);
                    break;

            }
        }

        public void Error(string message, Dictionary<string, string> objectInfor = null, Exception ex = null, [CallerMemberName] string memberName = "")
        {
            LogSeverity severity = LogSeverity.Info;
            prop = new { ActionName = memberName };
            switch (severity)
            {
                case LogSeverity.Info:
                    Info(message, objectInfor);
                    break;
                case LogSeverity.Fatal:
                case LogSeverity.Error:
                case LogSeverity.Trace:
                    Error1(message, objectInfor, ex);
                    break;
                case LogSeverity.Warn:
                case LogSeverity.Debug:
                    Warn(message, objectInfor);
                    break;

            }
        }

        public void Information(string message, Dictionary<string, string> objectInfor = null, Exception ex = null, [CallerMemberName] string memberName = "")
        {
            LogSeverity severity = LogSeverity.Info;
            prop = new { ActionName = memberName };
            switch (severity)
            {
                case LogSeverity.Info:
                    Info(message, objectInfor);
                    break;
                case LogSeverity.Fatal:
                case LogSeverity.Error:
                case LogSeverity.Trace:
                    Error1(message, objectInfor, ex);
                    break;
                case LogSeverity.Warn:
                case LogSeverity.Debug:
                    Warn(message, objectInfor);
                    break;

            }
        }


        private void Info(string message, Dictionary<string, string> objectInfor)
        {
            if (objectInfor != null && objectInfor.Count > 0)
            {
                message = message + "{item}";
            }
            _nlog.WithProperty("prop", prop).Info(message, objectInfor);
        }

        private void Error1(string message, Dictionary<string, string> objectInfor, Exception ex)
        {
            if (objectInfor != null && objectInfor.Count > 0)
            {
                message = message + "{item}";
            }
            _nlog.WithProperty("prop", prop).Error(ex, message, objectInfor);

        }


        private void Warn(string message, Dictionary<string, string> objectInfor)
        {
            if (objectInfor != null && objectInfor.Count > 0)
            {
                message = message + "{item}";
            }
            _nlog.WithProperty("prop", prop).Warn(message, objectInfor);

        }

    }
}
