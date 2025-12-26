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
using UniversityManagement.Models.Grade;
using UniversityManagement.Models.News;
using UniversityManagement.Models.Resources;
using UniversityManagement.Models.Score;

namespace UniversityManagement.Services.Services
{
    public interface IGradeService
    {
        Task<PagingResultDto<GradeModel>> SearchGradeAsync(int pageIndex, int pageSize);
    }
    public class GradeService : IGradeService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<GradeService>();
        private readonly IUnitOfWork _unitOfWork;

        public GradeService(IMapper mapper, IUnitOfWork unitOfWork)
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
        public async Task<PagingResultDto<GradeModel>> SearchGradeAsync(int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var gradeList = await _unitOfWork.GradeRepository.GetAll();
                
                var news = gradeList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<GradeModel>(h)).ToList();

                return new PagingResultDto<GradeModel>(gradeList.Count(), news);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }


    }
}
