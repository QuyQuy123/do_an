using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Subjects;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.Class;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Resources;

namespace UniversityManagement.Services.Services
{
    public interface IClassService
    {
        Task<PagingResultDto<ClassModel>> SearchClassAsync(string role, string userId, int? gradeId, int pageIndex, int pageSize);
        Task<PagingResultDto<SubjectModel>> GetSubjectByClass(string role, string userId, int classId, int pageIndex, int pageSize);
        Task<BaseResponseNew<Class>> Create(ClassModel model);
        Task<BaseResponseNew<Class>> Detail(int classId);
        Task<BaseResponseNew<Class>> Edit(ClassModel model);
        Task<BaseResponseNew<List<ClassSubject>>> AddClassSubject(int classId, List<int> subjectId);
    }
    public class ClassService : IClassService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<ClassService>();
        private readonly IUnitOfWork _unitOfWork;

        public ClassService(IMapper mapper, IUnitOfWork unitOfWork)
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
        public async Task<PagingResultDto<ClassModel>> SearchClassAsync(string role, string userId, int? gradeId, int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var classList = await _unitOfWork.ClassRepository.GetAll();
                if (gradeId != null)
                {
                    classList = classList.Where(x => x.GradeId == gradeId);
                }
                var classListResponse = classList.OrderByDescending(x => x.LastUpdatedDate).Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<ClassModel>(h)).ToList();
                var homeRoomTeacherId = classListResponse.Select(x => x.HomeRoomTeacherId).ToList();
                var teacherList = (await _unitOfWork.UserRepository.FindBy(x => homeRoomTeacherId.Contains(x.Id))).ToList();
                foreach (var item in classListResponse)
                {
                    var teacher = teacherList.FirstOrDefault(x => x.Id == item.HomeRoomTeacherId);
                    if (teacher != null)
                    {
                        item.HomeRoomTeacherName = teacher.FullName;
                    }
                }
                return new PagingResultDto<ClassModel>(classList.Count(), classListResponse);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<PagingResultDto<SubjectModel>> GetSubjectByClass(string role, string userId, int classId, int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var subjectIdList = (await _unitOfWork.ClassSubjectRepository.FindBy(x => x.ClassId == classId)).Select(x => x.SubjectId).ToList();
                if (subjectIdList.Count > 0)
                {
                    var subjectList = await _unitOfWork.SubjectRepository.FindBy(x => subjectIdList.Contains(x.Id));
                    var subjectListResponse = subjectList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(h => _mapper.Map<SubjectModel>(h)).ToList();

                    return new PagingResultDto<SubjectModel>(subjectList.Count(), subjectListResponse);
                }
                return new PagingResultDto<SubjectModel>(0, null);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<Class>> Create(ClassModel model)
        {
            var classByName = await _unitOfWork.ClassRepository.Get(x => x.Name == model.Name);
            if (classByName != null)
            {
                return BaseResponseNew<Class>.FailedMessage("Đã tồn tại lớp này");
            }
            var resp = await _unitOfWork.ClassRepository.Add(_mapper.Map<Class>(model));
            var chatGroup = await _unitOfWork.ChatGroupRepository.Add(new ChatGroup
            {
                Name = "Nhóm lớp " + model.Name,
                ClassName = model.Name
            });
            var chatGroupUser = new List<ChatGroupUser> {
                        new ChatGroupUser {
                        GroupId = chatGroup.Id,
                        UserId = model.HomeRoomTeacherId,
                    }
                    };
            var subject = await _unitOfWork.SubjectRepository.GetAll();
            var classSubject = new List<ClassSubject>();
            foreach (var item in subject)
            {
                classSubject.Add(new ClassSubject
                {
                    ClassId = resp.Id,
                    SubjectId = item.Id
                });
            }
            await _unitOfWork.ClassSubjectRepository.BulkInsert(classSubject);
            await _unitOfWork.ChatGroupUserRepository.BulkInsert(chatGroupUser);
            await _unitOfWork.SaveChange();
            return BaseResponseNew<Class>.Success(resp);
        }

        public async Task<BaseResponseNew<Class>> Detail(int classId)
        {
            var resp = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
            return BaseResponseNew<Class>.Success(resp);
        }

        public async Task<BaseResponseNew<Class>> Edit(ClassModel model)
        {
            await _unitOfWork.ClassRepository.Update(_mapper.Map<Class>(model));
            await _unitOfWork.SaveChange();
            return BaseResponseNew<Class>.Success(_mapper.Map<Class>(model));
        }
        public async Task<BaseResponseNew<List<ClassSubject>>> AddClassSubject(int classId, List<int> subjectIds)
        {
            if (classId <= 0)
                return BaseResponseNew<List<ClassSubject>>.FailedMessage("classId không hợp lệ");

            if (subjectIds == null || subjectIds.Count == 0)
                return BaseResponseNew<List<ClassSubject>>.Success(new List<ClassSubject>());
            var uniqueSubjectIds = subjectIds.Distinct().ToList();
            var existedRows = await _unitOfWork.ClassSubjectRepository
                .FindBy(x => x.ClassId == classId && uniqueSubjectIds.Contains(x.SubjectId));

            var existedSet = existedRows?
                .Select(x => x.SubjectId)
                .ToHashSet()
                ?? new HashSet<int>();
            var toInsertIds = uniqueSubjectIds.Where(id => !existedSet.Contains(id)).ToList();

            if (toInsertIds.Count == 0)
                return BaseResponseNew<List<ClassSubject>>.Success(new List<ClassSubject>());
            var newClassSubjects = toInsertIds
                .Select(id => new ClassSubject { ClassId = classId, SubjectId = id })
                .ToList();
            await _unitOfWork.ClassSubjectRepository.BulkInsert(newClassSubjects);
            await _unitOfWork.SaveChange();
            return BaseResponseNew<List<ClassSubject>>.Success(newClassSubjects);
        }

    }
}
