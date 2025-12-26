using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using UniversityManagement.Business;
using UniversityManagement.Business.Common;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Infrastructure.Services;
using UniversityManagement.Services.Services;

namespace UniversityManagement.Core
{
    public static class IocConfig
    {
        public static void RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            
        }

        public static async void Register(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();
            // Context
            services.AddHttpContextAccessor();
            //services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            // Identity services
            services.AddIdentity<User, Role>()
                .AddEntityFrameworkStores<MainDbContext>()
                .AddDefaultTokenProviders();

            services.TryAddScoped<IUserValidator<User>, UserValidator<User>>();
            services.TryAddScoped<IPasswordValidator<User>, PasswordValidator<User>>();
            services.TryAddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.TryAddScoped<ILookupNormalizer, UpperInvariantLookupNormalizer>();
            services.TryAddScoped<IRoleValidator<User>, RoleValidator<User>>();
            // No interface for the error describer so we can add errors without rev'ing the interface
            services.TryAddScoped<IdentityErrorDescriber>();
            services.TryAddScoped<ISecurityStampValidator, SecurityStampValidator<User>>();
            services.TryAddScoped<ITwoFactorSecurityStampValidator, TwoFactorSecurityStampValidator<User>>();

            services.TryAddScoped<IUserClaimsPrincipalFactory<User>, UserClaimsPrincipalFactory<User, Role>>();
            services.TryAddScoped<UserManager<User>>();
            services.TryAddScoped<SignInManager<User>>();
            services.TryAddScoped<RoleManager<Role>>();

            // Db
            services.AddDbContextPool<MainDbContext>((serviceProvider, optionsBuilder) =>
            {
                //optionsBuilder.UseSqlServer(configuration.GetConnectionString(Constants.Database.MainDBContext)); 

                optionsBuilder.UseSqlServer(configuration.GetConnectionString(Constants.Database.MainDBContext),
                    options => options.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null));
                //.EnableSensitiveDataLogging()
                //.UseLoggerFactory(LoggerFactory.Create(builder =>
                //{

                //    builder.AddSerilog(new LoggerConfiguration()
                //           .MinimumLevel.Debug()
                //          .WriteTo.Async(c => c.File($"SQLLogs/{DateTime.Now.ToString("dd-MM-yyyy")}/{DateTime.Now.ToString("dd-MM-yyyy")}.txt",
                //                outputTemplate: "[{Timestamp:dd-MM-yyyy HH:mm:ss.fff} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}",
                //                //fileSizeLimitBytes: 4194304,
                //                rollingInterval: RollingInterval.Hour,
                //                shared: true
                //                ))
                //           .CreateLogger());
                //}));
            });
            //services.AddScoped<Common.Data.IDbContextFactory<MainDbContext>, MainDbContextFactory>();
            //services.AddScoped<IMongoDBContext, MongoDBContext>();
            //Insurance Core


            services.AddScoped<IUriHelper, UriHelper>();
            services.AddScoped<INewsService, NewsService>();
            services.AddScoped<IScoreService, ScoreService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRoleManager, RoleManager>();
            services.AddScoped<IUserManager, UserManager>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IGradeService, GradeService>();
            services.AddScoped<IClassService, ClassService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<IFeedbackService, FeedbackService>();
            services.AddScoped<IHomeworkService, HomeworkService>();

            services.AddScoped<ILunchRegistrationService, LunchRegistrationService>();
            services.AddScoped<IApplicationFormService, ApplicationFormService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IMenuService, MenuService>();

            services.AddScoped<IScheduleService, ScheduleService>();
            services.AddScoped<IUriHelper, UriHelper>();

        }
    }
}
