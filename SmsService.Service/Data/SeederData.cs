using Microsoft.EntityFrameworkCore;
using SmsService.Service.Data;
using SmsService.Service.Models;
using System.ComponentModel;

namespace Services.AuthApi.Data
{
    public interface IDataSeeder
    {
        Task SeedAllAsync();
    }
    public class DataSeeder : IDataSeeder
    {
        private readonly SmsDbContext _dbContext;
        public DataSeeder(SmsDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task SeedAllAsync()
        {
            try
            {
                var sms = new Sms()
                {
                    Code = "cbh-welcome",
                    Content = "Chào mừng bạn đến với Cổng bảo hiểm Việt Tín. Bạn có thể đăng nhập trên website https://congbaohiem.com.vn với thông tin {0}/{1}",
                    CreatedBy = "NghiaNV",
                    CreatedDate = DateTime.Now,
                    Description = "Tin nhắn chào mừng khách hàng mới",
                };
                var smsExist = await _dbContext.Sms.AnyAsync(x=> x.Code == sms.Code);
                if (smsExist)
                {
                    return;
                }
                await _dbContext.Sms.AddAsync(sms);
                await _dbContext.SaveChangesAsync();
                return;
            }
            catch (Exception ex)
            {
                return;
            }

        }

    }
}
