using AutoMapper;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Infrastructure.Services;
using UniversityManagement.Models;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.News;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Services.Services
{
    public interface INewsService
    {
        Task<PagingResultDto<NewsModel>> SearchNewsAsync(string keyword, DateTime? startDate, DateTime? endDate, int? platformId, int pageIndex, int pageSize);
        Task<BaseResponse> CreateNewsAsync(NewsModel newsModel);
        Task<BaseResponse> UpdateNewsAsync(NewsModel newsModel);
        Task<BaseResponseNew<NewsModel>> GetNewsByIdAsync(Guid id);
        Task<BaseResponse> UpdateStatus(ActiveIntModel newsModel);
    }
    public class NewsService : INewsService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<NewsService>();
        private readonly IUnitOfWork _unitOfWork;

        public NewsService(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Filter faqs
        /// </summary>
        /// <param name="keyword">The keyword</param>
        /// <param name="startDate">The start date</param>
        /// <param name="endDate">The end date</param>
        /// <param name="active">Is Active</param>
        /// <returns></returns>
        public async Task<PagingResultDto<NewsModel>> SearchNewsAsync(string keyword, DateTime? startDate, DateTime? endDate, int? platformId, int pageIndex, int pageSize)
        {
            try
            {
                var entityIds = new List<string>();

                var data = (await _unitOfWork.NewsRepository.FindBy(
                        h => (
                            string.IsNullOrEmpty(keyword)
                            || h.Title.Contains(keyword)
                            || h.Content.Contains(keyword)
                        )
                        && !h.IsDeleted
                        && (startDate == null || h.CreatedDate.Date >= startDate.Value.Date)
                        && (endDate == null || h.CreatedDate.Date <= endDate.Value.Date)
                    )).OrderByDescending(x => x.Active).ThenByDescending(x => x.CreatedDate);
                var news = data.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<NewsModel>(h)).ToList();

                return new PagingResultDto<NewsModel>(data.Count(), news);
            }
            catch (Exception ex)
            {
                var errorObject = new { keyword, startDate, endDate, platformId, pageIndex, pageSize };
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        /// <summary>
        /// Create FAQ
        /// </summary>
        /// <param name="faqModel">The FAQ</param>
        /// <returns></returns>
        public async Task<BaseResponse> CreateNewsAsync(NewsModel newsModel)
        {
            try
            {
                newsModel.Active = true;
                var faq = await _unitOfWork.NewsRepository.Add(_mapper.Map<News>(newsModel));


                return BaseResponse.Ok("Tạo FAQ thành công", true);
            }
            catch (Exception ex)
            {
                _logger.Error("Create FAQ failed:{@ex}", ex);
                return null;
            }
        }

        /// <summary>
        /// Update faq
        /// </summary>
        /// <param name="faqModel">The faq</param>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateNewsAsync(NewsModel newsModel)
        {
            try
            {
                var news = await _unitOfWork.NewsRepository.Get(h => h.Id == newsModel.Id && !h.IsDeleted);
                if (news == null)
                    return BaseResponse.Ok("Không tìm thấy FAQ", false);
                news.Title = newsModel.Title;
                news.Content = newsModel.Content;
                news.Link = newsModel.Link;
                news.BannerImage = newsModel.BannerImage;
                await _unitOfWork.NewsRepository.Update(news);

                await _unitOfWork.SaveChange();
                return BaseResponse.Ok("Cập nhật FAQ thành công", true);
            }
            catch (Exception ex)
            {
                _logger.Error("Update FAQ failed:{@ex}", ex);
                return null;
            }
        }

        /// <summary>
        /// Get FAQ by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>FAQ</returns>
        public async Task<BaseResponseNew<NewsModel>> GetNewsByIdAsync(Guid id)
        {
            try
            {
                var news = await _unitOfWork.NewsRepository.Get(h => h.Id == id && h.Active == true && !h.IsDeleted);
                if (news == null)
                    return BaseResponseNew<NewsModel>.FailedMessage("Không tìm thấy News");
                var result = _mapper.Map<NewsModel>(news);
                return BaseResponseNew<NewsModel>.Success(result);
            }
            catch (Exception ex)
            {
                var errorObject = new { id };
                _logger.Error("Get FAQ failed: errorObject-{@errorObject} ex-{@ex}", errorObject, ex);
                return null;
            }
        }

        public async Task<BaseResponse> UpdateStatus(ActiveIntModel model)
        {
            try
            {
                var faq = await _unitOfWork.NewsRepository.Get(h => h.Id == model.Id && !h.IsDeleted);
                if (faq == null)
                    return BaseResponse.Ok("Không tìm thấy FAQ", false);
                faq.Active = model.Active;
                await _unitOfWork.NewsRepository.Update(faq);
                await _unitOfWork.SaveChange();
                return BaseResponse.Ok("Đổi trạng thái thành công", true);
            }
            catch (Exception ex)
            {
                _logger.Error("Change status FAQ failed:{@ex}", ex);
                return null;
            }

        }

    }
}
