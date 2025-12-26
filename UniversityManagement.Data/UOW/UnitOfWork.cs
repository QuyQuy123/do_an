using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.Repositories;

namespace UniversityManagement.Data.UOW
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository UserRepository { get; }
        ISysAdminRepository SysAdminRepository { get; }

        IRoleRepository RoleRepository { get; }
        ICustomerRepository CustomerRepository { get; }

        IOTPTransactionRepository OTPTransactionRepository { get; }

        //IPromoBulkSaleProductPackDetailRepository PromoBulkSaleProductPackDetailRepository { get; }
        //IPromoConditionBulkSaleRepository PromoConditionBulkSaleRepository { get; }

        IUserRoleRepository UserRoleRepository { get; }
        IRefreshTokenRepository RefreshTokenRepository { get; }
        INewsRepository NewsRepository { get; }
        IScoreRepository ScoreRepository { get; }
        INoteRepository NoteRepository { get; }

        //Service pack
        IClassRepository ClassRepository { get; }
        IClassScheduleRepository ClassScheduleRepository { get; }
        IStudentClassRepository StudentClassRepository { get; }
        IGradeRepository GradeRepository { get; }
        IClassSubjectRepository ClassSubjectRepository { get; }
        ISubjectRepository SubjectRepository { get; }
        IChatGroupUserRepository ChatGroupUserRepository { get; }
        IChatGroupRepository ChatGroupRepository { get; }
        IAttachmentRepository AttachmentRepository { get; }
        IMessageRepository MessageRepository { get; }
        INotificationRepository NotificationRepository { get; }
        IFeedbackRepository FeedbackRepository { get; }
        IHomeworkRepository HomeworkRepository { get; }
        IHomeworkSubmitRepository HomeworkSubmitRepository { get; }
        ILunchNoteRepository LunchNoteRepository { get; }
        ILunchRegistrationRepository LunchRegistrationRepository { get; }
        IApplicationFormRepository ApplicationFormRepository { get; }
        IPaymentRepository PaymentRepository { get; }

        Task CreateTransaction();
        Task Commit();
        Task Rollback();
        Task SaveChange();
        Task<Customer> CurrrentCustomer();
        Task<User> CurrrentUser();
        Task<List<T>> RawSqlQuery<T>(string query, Func<DbDataReader, T> map);

    }
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly MainDbContext _dbContext;
        private IDbContextTransaction _transaction;
        private readonly SignInManager<User> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UnitOfWork(MainDbContext dbContext, IHttpContextAccessor httpContextAccessor, SignInManager<User> signInManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _signInManager = signInManager;
            if (_dbContext == null)
            {
                _dbContext = dbContext;
                //_dbContext = dbContextFactory.GetContext();
                _dbContext.Database.SetCommandTimeout(600);
            }
            _signInManager = signInManager;
        }
        public IUserRepository UserRepository => new UserRepository(_dbContext, _httpContextAccessor);
        public ISysAdminRepository SysAdminRepository => new SysAdminRepository(_dbContext, _httpContextAccessor);
        public IRoleRepository RoleRepository => new RoleRepository(_dbContext, _httpContextAccessor);
        public ICustomerRepository CustomerRepository => new CustomerRepository(_dbContext, _httpContextAccessor);
        public IOTPTransactionRepository OTPTransactionRepository => new OTPTransactionRepository(_dbContext, _httpContextAccessor);

        //public IPromoBulkSaleProductPackDetailRepository PromoBulkSaleProductPackDetailRepository => new PromoBulkSaleProductPackDetailRepository(_dbContext, _httpContextAccessor);

        //public IPromoConditionBulkSaleRepository PromoConditionBulkSaleRepository => new PromoConditionBulkSaleRepository(_dbContext, _httpContextAccessor);

        public IUserRoleRepository UserRoleRepository => new UserRoleRepository(_dbContext);
        public IRefreshTokenRepository RefreshTokenRepository => new RefreshTokenRepository(_dbContext);
        public INewsRepository NewsRepository => new NewsRepository(_dbContext, _httpContextAccessor);
        public IScoreRepository ScoreRepository => new ScoreRepository(_dbContext, _httpContextAccessor);
        public INoteRepository NoteRepository => new NoteRepository(_dbContext, _httpContextAccessor);
        public IClassScheduleRepository ClassScheduleRepository => new ClassScheduleRepository(_dbContext, _httpContextAccessor);
        public IStudentClassRepository StudentClassRepository => new StudentClassRepository(_dbContext, _httpContextAccessor);
        public IClassRepository ClassRepository => new ClassRepository(_dbContext, _httpContextAccessor);
        public IGradeRepository GradeRepository => new GradeRepository(_dbContext, _httpContextAccessor);
        public IClassSubjectRepository ClassSubjectRepository => new ClassSubjectRepository(_dbContext, _httpContextAccessor);
        public ISubjectRepository SubjectRepository => new SubjectRepository(_dbContext, _httpContextAccessor);
        public IChatGroupUserRepository ChatGroupUserRepository => new ChatGroupUserRepository(_dbContext, _httpContextAccessor);
        public IChatGroupRepository ChatGroupRepository => new ChatGroupRepository(_dbContext, _httpContextAccessor);
        public IMessageRepository MessageRepository => new MessageRepository(_dbContext, _httpContextAccessor);
        public IAttachmentRepository AttachmentRepository => new AttachmentRepository(_dbContext, _httpContextAccessor);
        public INotificationRepository NotificationRepository => new NotificationRepository(_dbContext, _httpContextAccessor);
        public IFeedbackRepository FeedbackRepository => new FeedbackRepository(_dbContext, _httpContextAccessor);
        public IHomeworkSubmitRepository HomeworkSubmitRepository => new HomeworkSubmitRepository(_dbContext, _httpContextAccessor);
        public IHomeworkRepository HomeworkRepository => new HomeworkRepository(_dbContext, _httpContextAccessor);
        public ILunchNoteRepository LunchNoteRepository => new LunchNoteRepository(_dbContext, _httpContextAccessor);
        public ILunchRegistrationRepository LunchRegistrationRepository => new LunchRegistrationRepository(_dbContext, _httpContextAccessor);
        public IApplicationFormRepository ApplicationFormRepository => new ApplicationFormRepository(_dbContext, _httpContextAccessor);
        public IPaymentRepository PaymentRepository => new PaymentRepository(_dbContext, _httpContextAccessor);
        #region Transaction
        public async Task CreateTransaction()
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async Task Commit()
        {
            await _transaction.CommitAsync();
        }

        public async Task Rollback()
        {
            await _transaction.RollbackAsync();
        }
        public async Task<Customer> CurrrentCustomer()
        {
            if (_signInManager?.Context?.User?.Claims == null)
                return null;
            var userId = _signInManager.Context.User.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "";
            return await CustomerRepository.Get(x => x.UserId == userId, "User");

        }
        public async Task<User> CurrrentUser()
        {
            if (_signInManager?.Context?.User?.Claims == null)
                return null;
            var userName = _signInManager.Context.User.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? "";
            var userId = _signInManager.Context.User.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "";
            return await UserRepository.Get(x => x.Id == userId && x.UserName == userName);
        }
        public virtual async Task SaveChange()
        {
            await _dbContext.SaveChangesAsync();
        }


        public async Task<List<T>> RawSqlQuery<T>(string query, Func<DbDataReader, T> map)
        {
            using (var command = _dbContext.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = query;
                command.CommandType = CommandType.Text;
                command.CommandTimeout = int.MaxValue;
                _dbContext.Database.OpenConnection();

                using (var result = command.ExecuteReader())
                {
                    var entities = new List<T>();

                    while (result.Read())
                    {
                        entities.Add(map(result));
                    }

                    return entities;
                }
            }
        }

        #endregion

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects).
                }

                // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                // TODO: set large fields to null.

                disposedValue = true;
            }
        }

        // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
        // ~UnitOfWork()
        // {
        //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        //   Dispose(false);
        // }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);
            // TODO: uncomment the following line if the finalizer is overridden above.
            // GC.SuppressFinalize(this);
        }
        //TargetGroupRepository = new TargetGroupRepository(_dbContext, httpContextAccessor);
        //BannerRepository = new BannerRepository(_dbContext, httpContextAccessor);
        //ProviderPolicyRepository = new ProviderPolicyRepository(_dbContext, httpContextAccessor);
        //ProviderHistoryRepository = new ProviderHistoryRepository(_dbContext, httpContextAccessor);
        //UserRepository = new UserRepository(_dbContext, httpContextAccessor);
        //ProductRepository = new ProductRepository(_dbContext, httpContextAccessor);
        //StoredFileRepository = new StoredFileRepository(_dbContext, httpContextAccessor);
        //FAQRepository = new FAQRepository(_dbContext, httpContextAccessor);
        //RoleRepository = new RoleRepository(_dbContext, httpContextAccessor);
        //SysAdminRepository = new SysAdminRepository(_dbContext);
        //ProductCategoryRepository = new ProductCategoryRepository(_dbContext);
        //ProductProviderRepository = new ProductProviderRepository(_dbContext, httpContextAccessor);
        //ArticleRepository = new ArticleRepository(_dbContext, httpContextAccessor);
        //ArticleCategoryRepository = new ArticleCategoryRepository(_dbContext, httpContextAccessor);
        //CampaignRepository = new CampaignRepository(_dbContext, httpContextAccessor);
        //IndemnityRequestRepository = new IndemnityRequestRepository(_dbContext, httpContextAccessor);
        //IndemnityRequestHistoryRepository = new IndemnityRequestHistoryRepository(_dbContext, httpContextAccessor);
        //OrderRepository = new OrderRepository(_dbContext, httpContextAccessor);
        //TransactionHistoryRepository = new TransactionHistoryRepository(_dbContext);
        //CustomerRepository = new CustomerRepository(_dbContext, httpContextAccessor);
        //PolicyRepository = new PolicyRepository(_dbContext, httpContextAccessor);
        //PaymentMethodRepository = new PaymentMethodRepository(_dbContext, httpContextAccessor);
        //ProductPackDetailRepository = new ProductPackDetailRepository(_dbContext, httpContextAccessor);
        //PolicyExtensionHistoryRepository = new PolicyExtensionHistoryRepository(_dbContext);
        //ProductPackRepository = new ProductPackRepository(_dbContext, httpContextAccessor);
        //OrderAttributeSettingRepository = new OrderAttributeSettingRepository(_dbContext);
        //ProductAttributeRepository = new ProductAttributeRepository(_dbContext, httpContextAccessor);
        //CustomerFamilyRepository = new CustomerFamilyRepository(_dbContext, httpContextAccessor);
        //RequestJsonStructureRepository = new RequestJsonStructureRepository(_dbContext, httpContextAccessor);
        //ProductSaleMethodCommissionRepository = new ProductSaleMethodCommissionRepository(_dbContext, httpContextAccessor);
        //ProductPackDetailPaymentRepository = new ProductPackDetailPaymentRepository(_dbContext, httpContextAccessor);
        //BenefitRepository = new BenefitRepository(_dbContext, httpContextAccessor);
        //BenefitSettingRepository = new BenefitSettingRepository(_dbContext, httpContextAccessor);
        //RequestJsonMappingRepository = new RequestJsonMappingRepository(_dbContext, httpContextAccessor);
        //RateChargeRepository = new RateChargeRepository(_dbContext, httpContextAccessor);
        //CommunicationMethodRepository = new CommunicationMethodRepository(_dbContext, httpContextAccessor);
        //ProductAttributeSettingRepository = new ProductAttributeSettingRepository(_dbContext);
        //JobRepository = new JobRepository(_dbContext);
        //CampaignCommunicationMethodRepository = new CampaignCommunicationMethodRepository(_dbContext);
        //CampaignProductRepository = new CampaignProductRepository(_dbContext);
        //SaleSettingRepository = new SaleSettingRepository(_dbContext);
        //SMSChasingRepository = new SMSChasingRepository(_dbContext, httpContextAccessor);
        //ProductOrderConfigRepository = new ProductOrderConfigRepository(_dbContext, httpContextAccessor);
        //OTPTransactionRepository = new OTPTransactionRepository(_dbContext);
        //APITransactionRepository = new APITransactionRepository(_dbContext);
        //IpBlackListRepository = new IpBlackListRepository(_dbContext, httpContextAccessor);
        #endregion
    }
}
