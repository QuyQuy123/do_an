using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Renci.SshNet.Common;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using UniversityManagement.Models.DTOs.PagingDto;
using UniversityManagement.Models.Homework;
using UniversityManagement.Models.HomeworkSubmit;
using UniversityManagement.Models.Resources;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Services.Services
{
    public interface IHomeworkService
    {
        Task<PagingResultDto<object>> SearchHomework(int classScheduleId, string userId, List<string> roles, int pageIndex, int pageSize);
        Task<BaseResponseNew<object>> CreateHomework(string userId, HomeworkModel model);

        Task<BaseResponseNew<object>> EditHomework(string userId, List<string> roles, HomeworkModel model);
        Task<PagingResultDto<SearchHomeworkSubmitResponse>> SearchHomeworkSubmit(string userId, Guid homeworkId, List<string> roles, int pageIndex, int pageSize);
        Task<BaseResponseNew<object>> HomeworkSubmit(string userId, List<string> roles, HomeworkSubmitModel model);
        Task<BaseResponseNew<object>> HomeworkSubmitEdit(string userId, List<string> roles, HomeworkSubmitModel model);
    }
    public class HomeworkService : IHomeworkService
    {

        readonly IMapper _mapper;
        private readonly ILogger _logger = Log.ForContext<HomeworkService>();
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<ChatHub> _hub;

        public HomeworkService(IMapper mapper, IUnitOfWork unitOfWork, IHubContext<ChatHub> hub)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _hub = hub;
        }

        /// <summary>
        /// Filter faqs
        /// </summary>
        /// <param name="keyword">The keyword</param>
        /// <param name="startDate">The start date</param>
        /// <param name="endDate">The end date</param>
        /// <param name="active">Is Active</param>
        /// <returns></returns>
        public async Task<PagingResultDto<object>> SearchHomework(int classScheduleId, string userId, List<string> roles, int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var responseList = (await _unitOfWork.HomeworkRepository
                .FindBy(x => x.ClassScheduleId == classScheduleId))
                .OrderByDescending(n => n.LastUpdatedDate)
                .Select(n => new
                {
                    n.Id,
                    n.Name,
                    n.Description,
                    n.HomeWorkFile,
                    n.Deadline,
                    n.ClassScheduleId,
                    n.LastUpdatedDate,
                });

                var response = responseList.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(x => (object)x).ToList();

                return new PagingResultDto<object>(responseList.Count(), response);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<object>> CreateHomework(string userId, HomeworkModel model)
        {
            await _unitOfWork.HomeworkRepository.Add(_mapper.Map<Homework>(model));
            var currentAcademicYear = StringHelper.GetCurrentAcademicYear();
            var classSchedule = await _unitOfWork.ClassScheduleRepository.Get(x => x.Id == model.ClassScheduleId && x.AcademicYear == currentAcademicYear, "Subject");
            var classBySchedule = await _unitOfWork.ClassRepository.Get(x => x.Id == classSchedule.ClassId);
            var studentList = (await _unitOfWork.StudentClassRepository.FindBy(x => x.ClassId == classSchedule.ClassId && !x.IsDeleted, "Student")).ToList();
            var notiList = new List<Notification>();
            var userSend = await _unitOfWork.UserRepository.Get(x => x.Id == userId); // lay giao vien gui

            foreach (var item in studentList)
            {
                var noti = new Notification
                {
                    UserId = item.Student.ParentId,
                    SenderFullName = userSend.FullName,
                    Title = $"Bài tập về nhà môn {classSchedule.Subject.Name} ngày {classSchedule.Date.ToString("dd/MM/yyyy")}",
                    NotificationType = NotificationType.Homework,
                    IsRead = false
                };
                notiList.Add(noti);
                await _hub.Clients.Group($"USER_{item.Student.ParentId}")
                  .SendAsync("ReceiveNotification", noti);
            }
            await _unitOfWork.NotificationRepository.BulkInsert(notiList);
            return BaseResponseNew<object>.SuccessMessage("Thêm mới thành công");
        }
        public async Task<BaseResponseNew<object>> EditHomework(string userId, List<string> roles, HomeworkModel model)
        {
            var homework = await _unitOfWork.HomeworkRepository.Get(m => m.Id == model.Id);

            if (homework == null)
                return BaseResponseNew<object>.FailedMessage("Không tìm thấy homework");
            homework.HomeWorkFile = model.HomeWorkFile;
            homework.Description = model.Description;
            await _unitOfWork.HomeworkRepository.Update(homework);
            await _unitOfWork.SaveChange();

            return BaseResponseNew<object>.SuccessMessage("Chỉnh sửa thành công");
        }

        public async Task<PagingResultDto<SearchHomeworkSubmitResponse>> SearchHomeworkSubmit(string userId, Guid homeworkId, List<string> roles, int pageIndex, int pageSize)
        {
            try
            {
                //var classModel = await _unitOfWork.ClassRepository.Get(x => x.Id == classId);
                var responseList = (await _unitOfWork.HomeworkSubmitRepository
                .FindBy(x => x.HomeworkId == homeworkId && (roles.Contains(RoleName.Admin) || roles.Contains(RoleName.Teacher) || x.UserId == userId || x.User.ParentId == userId) && x.ReplyFrom == null, "User"))
                .OrderByDescending(n => n.LastUpdatedDate)
                .Select(n => new SearchHomeworkSubmitResponse
                {
                    Id = n.Id,
                    SubmitFile = n.SubmitFile,
                    Note = n.Note,
                    HomeworkId = n.HomeworkId,
                    ReplyFrom = n.ReplyFrom,
                    LastUpdatedDate = n.LastUpdatedDate,
                    UserId = n.UserId,
                    StudentName = n.User.FullName,
                    StudentDOB = n.User.DOB.ToString("dd/MM/yyyy")
                });

                var response = responseList.OrderByDescending(x => x.LastUpdatedDate).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                foreach (var item in response)
                {
                    var homeworkSubmitReply = await _unitOfWork.HomeworkSubmitRepository.Get(x => x.ReplyFrom == item.Id, "User");
                    if (homeworkSubmitReply != null)
                    {
                        item.ReplyInfo = _mapper.Map<SearchHomeworkSubmitReply>(homeworkSubmitReply);
                        item.ReplyInfo.TeacherName = homeworkSubmitReply.User?.FullName;
                        item.ReplyInfo.TeacherDOB = homeworkSubmitReply.User?.DOB.ToString("dd/MM/yyyy");
                    }


                }
                return new PagingResultDto<SearchHomeworkSubmitResponse>(responseList.Count(), response);
            }
            catch (Exception ex)
            {
                _logger.Error(Messages.FAQGetFail, ex);
                throw new ApplicationException(Messages.FAQGetFail);
            }
        }

        public async Task<BaseResponseNew<object>> HomeworkSubmit(string userId, List<string> roles, HomeworkSubmitModel model)
        {
            if (model.ReplyFrom != null && roles.Contains(RoleName.Parent))
            {
                return BaseResponseNew<object>.SuccessMessage("Gửi thất bại");
            }
            await _unitOfWork.HomeworkSubmitRepository.Add(new HomeworkSubmit
            {
                SubmitFile = model.SubmitFile,
                Note = model.Note,
                HomeworkId = model.HomeworkId,
                ReplyFrom = model.ReplyFrom,
                UserId = roles.Contains(RoleName.Teacher) || roles.Contains(RoleName.Admin) ? userId : model.UserId,
            });

            if (model.ReplyFrom != null)
            {
                var userIdSubmit = (await _unitOfWork.HomeworkSubmitRepository.Get(x => x.Id == model.ReplyFrom)).UserId;
                var idParent = (await _unitOfWork.UserRepository.Get(x => x.Id == userIdSubmit)).ParentId;
                var userSend = await _unitOfWork.UserRepository.Get(x => x.Id == userId); // lay giao vien gui
                await _unitOfWork.NotificationRepository.Add(new Notification
                {
                    UserId = idParent,
                    SenderFullName = userSend.FullName,
                    Title = $"Nhận xét bài tập về nhà",
                    NotificationType = NotificationType.Homework
                });
            }
            return BaseResponseNew<object>.SuccessMessage("Gửi thành công");
        }

        public async Task<BaseResponseNew<object>> HomeworkSubmitEdit(string userId, List<string> roles, HomeworkSubmitModel model)
        {
            var homeworkSubmit = await _unitOfWork.HomeworkSubmitRepository.Get(x => x.Id == model.Id);
            homeworkSubmit.SubmitFile = model.SubmitFile;
            homeworkSubmit.Note = model.Note;
            await _unitOfWork.HomeworkSubmitRepository.Update(homeworkSubmit);
            await _unitOfWork.SaveChange();
            return BaseResponseNew<object>.SuccessMessage("Cập nhật thành công");
        }
    }
}
