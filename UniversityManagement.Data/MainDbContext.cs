using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;
namespace UniversityManagement.Data
{
    //public class MainDbContext : AuditIdentityDbContext<User, Role, string, IdentityUserClaim<string>, UserRole, IdentityUserLogin<string>, RoleClaim, IdentityUserToken<string>>
    //[AuditDbContext(Mode = AuditOptionMode.OptOut, IncludeEntityObjects = false, AuditEventType = "{database}_{context}")]
    public class MainDbContext : IdentityDbContext<User, Role, string, IdentityUserClaim<string>, UserRole, IdentityUserLogin<string>, RoleClaim, IdentityUserToken<string>>
    {
        private static readonly MethodInfo _propertyMethod = typeof(EF).GetMethod(nameof(EF.Property), BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(typeof(bool));

        public MainDbContext(DbContextOptions<MainDbContext> options) : base(options)
        {

        }

        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<StudentClass> StudentClasses { get; set; }
        public DbSet<ClassSchedule> ClassSchedules { get; set; }
        public DbSet<Customer> Customers { get; set; }

        public DbSet<SysAdmin> SysAdmins { get; set; }

        public DbSet<OTPTransaction> OTPTransactions { get; set; }
        public DbSet<News> News { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<ClassSubject> ClassSubjects { get; set; }
        public DbSet<Score> Scores { get; set; }
        public DbSet<ChatGroup> ChatGroups { get; set; }
        public DbSet<ChatGroupUser> ChatGroupUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<HomeworkSubmit> HomeworkSubmits { get; set; }
        public DbSet<LunchNote> LunchNotes { get; set; }
        public DbSet<LunchRegistration> LunchRegistrations { get; set; }
        public DbSet<ApplicationForm> ApplicationForms { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // Menu entities
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<WeeklyMenu> WeeklyMenus { get; set; }
        public DbSet<MenuDish> MenuDishes { get; set; }
        public DbSet<DishRating> DishRatings { get; set; }


        public override int SaveChanges()
        {
            //BeforeSaveChanges();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            //BeforeSaveChanges();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        //private async void BeforeSaveChanges()
        //{
        //	var modifiedEntities = ChangeTracker.Entries()
        //		.Where(e => e.State != EntityState.Added)
        //		.ToList();
        //	//var auditLogs = new List<EventLogs>();
        //	foreach (var modifiedEntity in modifiedEntities)
        //	{
        //		bool isIgnoreAudit = false;
        //		try
        //		{
        //			isIgnoreAudit = Attribute.IsDefined(modifiedEntity.Entity.GetType(), typeof(DisableAuditingAttribute));
        //		}
        //		catch
        //		{
        //			isIgnoreAudit = false;
        //		}
        //		if (isIgnoreAudit) continue;

        //		var userId = "";
        //		try
        //		{
        //			if (modifiedEntity.State == EntityState.Added)
        //				userId = modifiedEntity.Property("CreatedBy") != null && modifiedEntity.Property("CreatedBy").CurrentValue != null ? modifiedEntity.Property("CreatedBy").CurrentValue.ToString() : "Null";
        //			else
        //				userId = modifiedEntity.Property("LastUpdatedBy") != null && modifiedEntity.Property("LastUpdatedBy").CurrentValue != null ? modifiedEntity.Property("LastUpdatedBy").CurrentValue.ToString() : "Null";
        //		}
        //		catch
        //		{
        //			userId = "Null";
        //		}
        //		var changes = GetChanges(modifiedEntity);
        //		if (!string.IsNullOrEmpty(changes) && changes != "{}")
        //		{
        //			//var auditLog = new AuditLog
        //			//{
        //			//	TableName = modifiedEntity.Entity.GetType().Name,
        //			//	Type = modifiedEntity.State.ToString(),
        //			//	ChangeTime = DateTime.UtcNow,
        //			//	Changes = changes,
        //			//	UserId = userId
        //			//};
        //			//auditLogs.Add(auditLog);

        //		}
        //		//AuditLogs.Add(auditLog);
        //	}
        //	//AuditLogs.AddRange(auditLogs);
        //	//if (auditLogs.Any())
        //	//{
        //		//using var serviceScope = this.GetInfrastructure().CreateScope();
        //		//var _mongoDBContext = serviceScope.ServiceProvider.GetRequiredService<IMongoDBContext>();
        //		//if (_mongoDBContext != null)
        //		//{
        //		//	var auditCollection = _mongoDBContext.GetCollection<AuditLog>(typeof(AuditLog).Name);
        //		//	await auditCollection.InsertManyAsync(auditLogs);
        //		//}
        //	//}
        //}
        //private static string GetChanges(EntityEntry entity)
        //{
        //	var changes = new StringBuilder();
        //	foreach (var property in entity.OriginalValues.Properties)
        //	{
        //		bool isIgnoreAudit = false;
        //		try
        //		{
        //			isIgnoreAudit = Attribute.IsDefined(entity.Entity.GetType().GetProperty(property.Name), typeof(DisableAuditingAttribute));
        //		}
        //		catch
        //		{
        //			isIgnoreAudit = false;
        //		}
        //		if (isIgnoreAudit) continue;

        //		var originalValue = entity.OriginalValues[property];
        //		var currentValue = entity.CurrentValues[property];
        //		if (!Equals(originalValue, currentValue))
        //		{
        //			changes.AppendLine($"{property.Name}: From '{originalValue}' to '{currentValue}' \\n");
        //		}
        //	}
        //	return changes.ToString();
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                // Each User can have many UserClaims
                b.HasMany(e => e.Claims)
                    .WithOne()
                    .HasForeignKey(uc => uc.UserId)
                    .IsRequired();

                // Each User can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.User)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();
            });

            modelBuilder.Entity<Role>(b =>
            {
                // Each Role can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.Role)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();
            });

            

            //modelBuilder.Entity<CampaignCommunicationMethod>()
            //.HasOne(ccm => ccm.Campaign)
            //.WithMany(c => c.CampaignCommunicationMethods)
            //.HasForeignKey(ccm => ccm.CampaignId);

            //modelBuilder.Entity<CampaignCommunicationMethod>()
            //.HasOne(ccm => ccm.CommunicationMethod)
            //.WithMany(cm => cm.CampaignCommunicationMethods)
            //.HasForeignKey(ccm => ccm.CommunicationMethodId);


            //modelBuilder.Entity<CampaignProduct>()
            //.HasOne(cp => cp.Campaign)
            //.WithMany(c => c.CampaignProducts)
            //.HasForeignKey(cp => cp.CampaignId);

            // Disable cascade delete system wide
            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys()).Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);



            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;

        }


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //     optionsBuilder.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
        //}

    }
}
