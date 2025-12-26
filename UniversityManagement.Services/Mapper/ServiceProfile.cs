using AutoMapper;
using System;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using UniversityManagement.Models;
using UniversityManagement.Models.ApplicationForm;
using UniversityManagement.Models.Class;
using UniversityManagement.Models.DTOs.Admin.Authorize;
using UniversityManagement.Models.DTOs.Admin.Customer;
using UniversityManagement.Models.Feedback;
using UniversityManagement.Models.Grade;
using UniversityManagement.Models.Homework;
using UniversityManagement.Models.HomeworkSubmit;
using UniversityManagement.Models.News;
using UniversityManagement.Models.Notification;

namespace UniversityManagement.Services.Mapper
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<User, UserModel>(); //Sample
            CreateMap<User, UsersAdminDetail>();
            CreateMap<User, UserAdminDto>();

            CreateMap<UserModel, UserAdminDto>()
                 .ForMember(h => h.CreatedDate, k => k.MapFrom(x => x.CreatedDate.ToString("dd/MM/yyyy")))
                 .ForMember(h => h.LastUpdatedDate, k => k.MapFrom(x => x.LastUpdatedDate.ToString("dd/MM/yyyy")));

            CreateMap<UserModel, User>()
                .ForMember(h => h.FullName, k => k.MapFrom(x => x.FullName ?? ""));

            CreateMap<News, NewsModel>();
            CreateMap<NewsModel, News>();

            CreateMap<Grade, GradeModel>();
            CreateMap<GradeModel, Grade>();

            CreateMap<Class, ClassModel>();
            CreateMap<ClassModel, Class>();

            CreateMap<Notification, NotificationModel>();
            CreateMap<NotificationModel, Notification>();

            CreateMap<Feedback, FeedbackModel>();
            CreateMap<FeedbackModel, Feedback>();

            CreateMap<Subject, SubjectModel>();
            CreateMap<SubjectModel, Subject>();

            CreateMap<Homework, HomeworkModel>();
            CreateMap<HomeworkModel, Homework>();
            CreateMap<HomeworkSubmit, HomeworkSubmitModel>();
            CreateMap<HomeworkSubmitModel, HomeworkSubmit>();
            CreateMap<SearchHomeworkSubmitReply, HomeworkSubmit>();
            CreateMap<HomeworkSubmit, SearchHomeworkSubmitReply>();
            CreateMap<Feedback, FeedbackModel>();
            CreateMap<FeedbackModel, Feedback>();
            CreateMap<ApplicationForm, ApplicationFormModel>();
            CreateMap<ApplicationFormModel, ApplicationForm>();

            CreateMap<Role, RoleModel>();
            CreateMap<RoleModel, Role>();

            CreateMap<Role, RoleAdminDto>()
                .ForMember(h => h.CreatedDate, k => k.MapFrom(x => x.CreatedDate.ToString("dd/MM/yyyy")))
                .ForMember(h => h.LastUpdatedDate, k => k.MapFrom(x => x.LastUpdatedDate.ToString("dd/MM/yyyy")));


            CreateMap<RoleModel, Role>();
            CreateMap<SysAdminModel, SysAdmin>();



            CreateMap<Customer, CustomerModel>();
            CreateMap<CustomerModel, Customer>();
            CreateMap<Customer, CustomerAdminDto>()
                  .ForMember(h => h.FullName, k => k.MapFrom(x => x.User.FullName))
                  .ForMember(h => h.PhoneNumber, k => k.MapFrom(x => x.User.PhoneNumber))
                  .ForMember(h => h.UserName, k => k.MapFrom(x => x.User.UserName))
                  .ForMember(h => h.Email, k => k.MapFrom(x => x.User.Email))
                  .ForMember(h => h.IdNumber, k => k.MapFrom(x => x.User.IdNumber))
                  .ForMember(h => h.Address, k => k.MapFrom(x => x.User.Address))
                  .ForMember(h => h.MBCif, k => k.MapFrom(x => x.User.MBCif))
                  .ForMember(h => h.Gender, k => k.MapFrom(x => x.User.Gender.GetDisplayName()))
                  .ForMember(h => h.CreatedDate, k => k.MapFrom(x => x.User.CreatedDate.ToString("dd/MM/yyyy")))
                  .ForMember(h => h.LastLogin, k => k.MapFrom(x => x.User.LastLogin.ToString("dd/MM/yyyy")))
                  .ForMember(h => h.DOB, k => k.MapFrom(x => x.User.DOB == DateTime.MinValue ? "" : x.User.DOB.ToString("dd/MM/yyyy")));
            CreateMap<Customer, CustomerAdminExportDto>()
                  .ForMember(h => h.FullName, k => k.MapFrom(x => x.User.FullName))
                  .ForMember(h => h.PhoneNumber, k => k.MapFrom(x => x.User.PhoneNumber))
                  .ForMember(h => h.UserName, k => k.MapFrom(x => x.User.UserName))
                  .ForMember(h => h.Email, k => k.MapFrom(x => x.User.Email))
                  .ForMember(h => h.IdNumber, k => k.MapFrom(x => x.User.IdNumber))
                  .ForMember(h => h.Address, k => k.MapFrom(x => x.User.Address))
                  .ForMember(h => h.MBCif, k => k.MapFrom(x => x.User.MBCif))
                  .ForMember(h => h.Gender, k => k.MapFrom(x => x.User.Gender.GetDisplayName()))
                  .ForMember(h => h.CreatedDate, k => k.MapFrom(x => x.User.CreatedDate.ToString("dd/MM/yyyy")))
                  .ForMember(h => h.LastLogin, k => k.MapFrom(x => x.User.LastLogin.ToString("dd/MM/yyyy")))
                  .ForMember(h => h.DOB, k => k.MapFrom(x => x.User.DOB == DateTime.MinValue ? "" : x.User.DOB.ToString("dd/MM/yyyy")));


        }
    }
}
