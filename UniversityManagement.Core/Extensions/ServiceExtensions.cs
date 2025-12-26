using Audit.Core;
using Audit.EntityFramework;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using StackExchange.Redis;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Options;
using UniversityManagement.Data;
using UniversityManagement.Infrastructure.Services;
using UniversityManagement.Services.Mapper;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Core.Extensions
{
	public static class ServiceExtensions
	{
		public static void CommonConfigure(this IServiceCollection services, IConfiguration configuration, string redisEndpoint)
		{
			//ConfigureAudit(configuration);


			services.RegisterOptions(configuration);
			services.Register(configuration);
			services.AddResponseCaching();
			//services.AddRazorPages();
			services.AddResponseCompression();
			services.AddAutoMapper(Assembly.GetAssembly(typeof(ServiceProfile)));
			services.Configure<IdentityOptions>(options =>
			{
				// Password settings.
				options.Password.RequireDigit = true;
				options.Password.RequireLowercase = true;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = false;
				options.Password.RequiredLength = 8;
				options.Password.RequiredUniqueChars = 1;

				// Lockout settings.
				options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(60);
				options.Lockout.MaxFailedAccessAttempts = 3;
				options.Lockout.AllowedForNewUsers = true;

				// User settings.
				options.User.AllowedUserNameCharacters =
			"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
				options.User.RequireUniqueEmail = false;
			});
			//var redis = ConnectionMultiplexer.Connect(redisEndpoint);
			//services.AddDataProtection().PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys");
			services.AddStackExchangeRedisCache(options =>
			{
				options.Configuration = redisEndpoint;
			});
			//services.AddSignalR();
		}
		public static void CmsConfigure(this IServiceCollection services, IConfiguration configuration, string redisEndpoint)
		{
		

			services.Configure<DataProtectionTokenProviderOptions>(options =>
			{
				options.TokenLifespan = TimeSpan.FromDays(1);
			});
			//services.ConfigureApplicationCookie(options =>
			//{
			//	// Cookie settings
			//	options.Cookie.HttpOnly = true;
			//	options.ExpireTimeSpan = TimeSpan.FromMinutes(120);
			//	options.LoginPath = "/Admin/Login";
			//	options.AccessDeniedPath = "/Admin/Logout";
			//	options.SlidingExpiration = true;
			//});

			services.AddDistributedMemoryCache();
			//services.AddSession(cf =>
			//{
			//	cf.IdleTimeout = TimeSpan.FromMinutes(120);
			//});
			services.AddControllersWithViews();
			services.AddSwaggerGen(c =>
			{
				//c.DocumentFilter<SwaggerApiFilter>();
				c.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "G27_fall2025",
					Version = "v1",
					Description = "G27_fall2025",
					Contact = new OpenApiContact { Name = "G27_fall2025", Email = "G27_fall2025" }
                });
				c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Name = "Authorization",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.ApiKey,
					BearerFormat = "JWT",
					Description = "Input your Bearer token in this format - Bearer {your token here} to access this API",
				});
				c.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
					{
						new OpenApiSecurityScheme
						{
							Reference = new OpenApiReference
							{
								Type = ReferenceType.SecurityScheme,
								Id = "Bearer",
							},
							Name = "Bearer",
							In = ParameterLocation.Header,
						}, new List<string>()
					},
			});
				c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
				// Đường dẫn đến file XML Comments
				var xmlFileController = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
				var xmlFileBusiness = $"UniversityManagement.Business.xml";
				var xmlFileCommon = $"UniversityManagement.Common.xml";
				var xmlFileCore = $"UniversityManagement.Core.xml";
				var xmlFileData = $"UniversityManagement.Data.xml";
				var xmlFileInfrastructure = $"UniversityManagement.Infrastructure.xml";
				var xmlFileModels = $"UniversityManagement.Models.xml";
				var xmlFileServices = $"UniversityManagement.Services.xml";
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileController));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileBusiness));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileCommon));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileCore));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileData));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileInfrastructure));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileModels));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileServices));
			});

			services.AddCors(options =>
			{
				var cors = configuration.GetValue<string>("UrlsAllowedByCors:Urls");
				if (!string.IsNullOrEmpty(cors))
				{
					var urls = cors.Split(",");
					options.AddPolicy("CorsPolicy", builder =>
						 builder.WithOrigins(urls)
						 .AllowAnyMethod()
						 .AllowAnyHeader()
						 .AllowCredentials()
						 .Build());
				}
				else
				{
					options.AddPolicy("CorsPolicy", builder =>
						builder.AllowAnyOrigin()
						.AllowAnyMethod()
						.AllowAnyHeader()
						.Build());
				}
			});


			services.AddResponseCaching(options =>
			{
				options.MaximumBodySize = 1024 * 1024 * 10;
				options.UseCaseSensitivePaths = true;
			});
			services.Configure<IdentityOptions>(options =>
			{
				// Password settings.
				options.Password.RequireDigit = true;
				options.Password.RequireLowercase = true;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = true;
				options.Password.RequiredLength = 8;
				options.Password.RequiredUniqueChars = 1;

				// Lockout settings.
				options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(60);
				options.Lockout.MaxFailedAccessAttempts = 3;
				options.Lockout.AllowedForNewUsers = true;

				// User settings.
				options.User.AllowedUserNameCharacters =
			"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
				options.User.RequireUniqueEmail = false;
			});
			
			services.UseJwtAuthentication(configuration);
			services.AddEndpointsApiExplorer();

			
		}
		public static Microsoft.AspNetCore.Authentication.AuthenticationBuilder UseJwtAuthentication(this IServiceCollection builder, IConfiguration configuration)
		{
			return builder.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
			})
				.AddJwtBearer(o =>
				{
#if DEBUG
		   o.RequireHttpsMetadata = false;
#else
					o.RequireHttpsMetadata = true;
#endif
					o.SaveToken = true;
					o.TokenValidationParameters = new TokenValidationParameters
					{
						//SignatureValidator = delegate (string token, TokenValidationParameters parameters)
						//{
						//    var jwt = new Microsoft.IdentityModel.JsonWebTokens.JsonWebToken(token);
						//    return jwt;
						//},
						ValidateIssuerSigningKey = true,
						ValidateIssuer = true,
						ValidateAudience = true,
						ValidateLifetime = true,
						ClockSkew = TimeSpan.Zero,
						ValidIssuer = configuration["JWTSettings:Issuer"],
						ValidAudience = configuration["JWTSettings:Audience"],
						IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWTSettings:Key"])),
						ValidAlgorithms = new List<string>() { SecurityAlgorithms.HmacSha256 }
					};
					o.Events = new JwtBearerEvents()
					{
						//OnTokenValidated = context =>
						//{
						//	var accessToken = context.SecurityToken as JwtSecurityToken;
						//	var userId = context.Principal.FindFirst(JwtRegisteredClaimNames.Jti);
						//	var cache = context.HttpContext.RequestServices.GetRequiredService<ICachingService>();
						//	if (userId != null && userId.ValueType == ClaimValueTypes.String)
						//	{
						//		var cacheToken = cache.GetEntry<List<UserTokenModel>>(string.Format(CachingEntityName.User_AccessToken, userId.Value));
						//		if (cacheToken == null || !cacheToken.Any(x => x.Token == accessToken?.RawData))
						//		{
						//			context.Response.StatusCode = 401;
						//			context.Response.ContentType = "application/json";
						//			return context.Response.WriteAsync(JsonConvert.SerializeObject(new Response<string>("Token invoked")));
						//		}
						//	}
						//	return Task.CompletedTask;
						//},

					};
				});
		}

		public static void ApiConfigure(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
		{
			//services.AddHangfire(x => x
			//	.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
			//	.UseSimpleAssemblyNameTypeSerializer()
			//	.UseRecommendedSerializerSettings()
			//	.UseSqlServerStorage(configuration.GetConnectionString(Constants.Database.MainDBContext)));
			//services.AddHangfireServer();
			services.Configure<DataProtectionTokenProviderOptions>(options =>
			{
				options.TokenLifespan = TimeSpan.FromDays(1);
			});
			services.AddEndpointsApiExplorer();
			services.AddControllers();
			services.AddSwaggerGen(c =>
			{
				//c.DocumentFilter<SwaggerApiFilter>();
				c.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "G27_fall2025",
					Version = "v1",
					Description = "G27_fall2025",
					Contact = new OpenApiContact {Name = "G27_fall2025", Email = "G27_fall2025" }
				});
				c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Name = "Authorization",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.ApiKey,
					BearerFormat = "JWT",
					Description = "Input your Bearer token in this format - Bearer {your token here} to access this API",
				});
				c.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
					{
						new OpenApiSecurityScheme
						{
							Reference = new OpenApiReference
							{
								Type = ReferenceType.SecurityScheme,
								Id = "Bearer",
							},
							Name = "Bearer",
							In = ParameterLocation.Header,
						}, new List<string>()
					},
			});
				c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
				// Đường dẫn đến file XML Comments
				var xmlFileController = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
				var xmlFileBusiness = $"UniversityManagement.Business.xml";
				var xmlFileCommon = $"UniversityManagement.Common.xml";
				var xmlFileCore = $"UniversityManagement.Core.xml";
				var xmlFileData = $"UniversityManagement.Data.xml";
				var xmlFileInfrastructure = $"UniversityManagement.Infrastructure.xml";
				var xmlFileModels = $"UniversityManagement.Models.xml";
				var xmlFileServices = $"UniversityManagement.Services.xml";
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileController));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileBusiness));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileCommon));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileCore));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileData));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileInfrastructure));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileModels));
				//c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFileServices));
			});

			//config.EnableCors();
			services.AddCors(options =>
			{
				var cors = configuration.GetValue<string>("UrlsAllowedByCors:Urls");
				if (!string.IsNullOrEmpty(cors))
				{
					var urls = cors.Split(",");
					options.AddPolicy("CorsPolicy", builder =>
						 builder.WithOrigins(urls)
						 .AllowAnyMethod()
						 .AllowAnyHeader()
						 .AllowCredentials()
						 .Build());
				}
				else
				{
					options.AddPolicy("CorsPolicy", builder =>
						builder.AllowAnyOrigin()
						.AllowAnyMethod()
						.AllowAnyHeader()
						.Build());
				}
			});

			

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
			})
				.AddJwtBearer(o =>
	   {
#if DEBUG
		   o.RequireHttpsMetadata = false;
#else
		   o.RequireHttpsMetadata = true;
#endif
		   o.SaveToken = true;
		   o.TokenValidationParameters = new TokenValidationParameters
		   {
			   //SignatureValidator = delegate (string token, TokenValidationParameters parameters)
			   //{
			   //    var jwt = new Microsoft.IdentityModel.JsonWebTokens.JsonWebToken(token);
			   //    return jwt;
			   //},
			   ValidateIssuerSigningKey = true,
			   ValidateIssuer = true,
			   ValidateAudience = true,
			   ValidateLifetime = true,
			   ClockSkew = TimeSpan.Zero,
			   ValidIssuer = configuration["JWTSettings:Issuer"],
			   ValidAudience = configuration["JWTSettings:Audience"],
			   IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWTSettings:Key"])),
			   ValidAlgorithms = new List<string>() { SecurityAlgorithms.HmacSha256 }
		   };
		   o.Events = new JwtBearerEvents()
		   {
			   //OnTokenValidated = context =>
			   //{
				  // var accessToken = context.SecurityToken as JwtSecurityToken;
				  // var userId = context.Principal.FindFirst(JwtRegisteredClaimNames.Jti);
				  // var cache = context.HttpContext.RequestServices.GetRequiredService<ICachingService>();
				  // if (userId != null && userId.ValueType == ClaimValueTypes.String)
				  // {
					 //  var cacheToken = cache.GetEntry<List<UserTokenModel>>(string.Format(CachingEntityName.User_AccessToken, userId.Value));
					 //  if (cacheToken == null || !cacheToken.Any(x => x.Token == accessToken?.RawData))
					 //  {
						//   context.Response.StatusCode = 401;
						//   context.Response.ContentType = "application/json";
						//   return context.Response.WriteAsync(JsonConvert.SerializeObject(new Response<string>("Token invoked")));
					 //  }
				  // }
				  // return Task.CompletedTask;
			   //},

		   };
	   });

			//var mongoOptions = configuration.GetSection("MongoDbSettings").Get<MongoOptions>();
			//var redisOption = configuration.GetSection("InsuranceRedis").Get<RedisOptions>();
			//var rootFolder = environment.ContentRootPath.Split('\\').First();
			//			services.AddHealthChecks()
			//				.AddCheck<ApiHealthCheck>(nameof(ApiHealthCheck))
			//				// Thêm các kiểm tra khác ở đây
			//				.AddSqlServer(configuration.GetConnectionString(Constants.Database.MainDBContext))
			//				.AddDbContextCheck<MainDbContext>()
			//				.AddMongoDb(mongoOptions.ConnectionString, name: "MongoDB", failureStatus: HealthStatus.Unhealthy)
			//				.AddRedis(redisOption.Host, "Redis", HealthStatus.Unhealthy)
			//				.AddSignalRHub("/signal")
			//				//.AddWindowsServiceHealthCheck("CongBaoHiem-Cloud-CDN", s => s.Status == System.ServiceProcess.ServiceControllerStatus.Running, name: "Service CDN")
			//				.AddWindowsServiceHealthCheck("RabbitMQ", s => s.Status == System.ServiceProcess.ServiceControllerStatus.Running, name: "RabbitMQ")
			//				//.AddWindowsServiceHealthCheck("baohiemviet consumer", s => s.Status == System.ServiceProcess.ServiceControllerStatus.Running, name: "Service gửi tin nhắn từ queue")
			//				.AddDiskStorageHealthCheck(s => s.AddDrive(rootFolder + "\\", 10240), name: "Bộ nhớ trống trên ổ đĩa") // 1024 MB (1 GB) free minimum
			//				.AddProcessAllocatedMemoryHealthCheck(10240, name: "Dữ liệu phân bổ trên memory") // 512 MB max allocated memory
			//				.AddApplicationInsightsPublisher();
			//			services.Configure<HealthCheckPublisherOptions>(options =>
			//			{
			//				options.Delay = TimeSpan.FromSeconds(60);
			//			});

			//#if DEBUG
			//			services.AddHealthChecksUI(s =>
			//			{
			//				s.AddHealthCheckEndpoint("Health check hệ thống", "BHV/Health-Check");
			//			}).AddInMemoryStorage();
			//#endif

		}
		public static void UpdateDatabase(this IServiceProvider serviceProvider)
		{
			using (var context = serviceProvider.GetService<MainDbContext>())
			{
				//context.Database.SetCommandTimeout(int.MaxValue);
				//context.Database.MigrateAsync().Wait();
				//context.Database.EnsureCreated();
			}

		}
		public class SwaggerApiFilter : IDocumentFilter
		{
			public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
			{
				swaggerDoc.Paths
					.Where(x => x.Key.ToLowerInvariant().StartsWith("/api/Article/CrawData"))
					.ToList()
					.ForEach(x => swaggerDoc.Paths.Remove(x.Key));
				//var blackList = swaggerDoc.Components.Schemas.Where(x => !x.Key.ToLower().Contains("abpframework"));
				//swaggerDoc.Components.Schemas.RemoveAll(blackList);

			}
		}

		//private static void ConfigureAudit(IConfiguration configuration)
		//{
		//	var settings = configuration.GetSection("MongoDbSettings").Get<MongoOptions>();
		//	// Cấu hình Audit.NET để sử dụng MongoDB
		//	Audit.Core.Configuration.Setup()
		//		  .UseMongoDB(config => config
		//				.ConnectionString(settings.ConnectionString)
		//				.Database(settings.DatabaseName)
		//				.Collection("EventLogs"))
		//		.WithCreationPolicy(EventCreationPolicy.InsertOnEnd);
		//		//.WithAction(x => x.OnScopeCreated(scope =>
		//		//{
		//		//	var efEvent = scope.GetEntityFrameworkEvent();
		//		//	if (efEvent != null)
		//		//	{
		//		//		// Filter out Added entities
		//		//		efEvent.Entries = efEvent.Entries.Where(e =>
		//		//			e.Table != "RefreshTokens"
		//		//			&& e.Action == "Update"
		//		//			).ToList();
		//		//		if (efEvent.Entries.Any())
		//		//			foreach (var entry in efEvent.Entries)
		//		//			{
		//		//				entry.Changes = entry.Changes.Where(c =>
		//		//				//c.ColumnName != "PasswordHash" &&
		//		//				//c.ColumnName != "LastUpdatedDate" &&
		//		//				//c.ColumnName != "LastUpdatedBy" &&
		//		//				//c.ColumnName != "CreatedBy" &&
		//		//				//c.ColumnName != "CreatedDate" &&
		//		//				c.NewValue != c.OriginalValue).ToList();
		//		//			}
		//		//	}
		//		//}))
		//		//;
		//}
	}
}
