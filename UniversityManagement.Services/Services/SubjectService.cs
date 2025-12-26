using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Services.Services
{
    public interface ISubjectService
    {
        Task<BaseResponseNew<List<Subject>>> GetSubjectAsync();
    }

    public class SubjectService : ISubjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponseNew<List<Subject>>> GetSubjectAsync()
        {
            try
            {
                var subjects = (await _unitOfWork.SubjectRepository.GetAll()).ToList();
                return BaseResponseNew<List<Subject>>.Success(subjects);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Get all subjects failed");
                return BaseResponseNew<List<Subject>>.FailedMessage(Messages.FAQGetFail);
            }
        }
    }
}
