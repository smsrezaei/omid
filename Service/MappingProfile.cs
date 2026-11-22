using AutoMapper;
using Entities.Models.ECommerce;
using Infrastructure.Contracts.Payment.Model;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto;
using Infrastructure.Shared.Dto.ECommerce;
using Infrastructure.Shared.Dto.Comment;
using Infrastructure.Shared.Dto.Common;
using Infrastructure.Shared.Dto.Message;
using Infrastructure.Shared.Dto.Observation;
using Infrastructure.Shared.Dto.Payment;
using Infrastructure.Shared.Dto.Permission;
using Infrastructure.Shared.Dto.Person;
using Infrastructure.Shared.Dto.ProblemReport;
using Infrastructure.Shared.Dto.UserRole;
using SadadPaymentGateway.Model;
using Infrastructure.Shared.Dto.Product;
using Infrastructure.Shared.Dto.FactorDto;
using Infrastructure.Shared.Dto.FactorDetail;

namespace Service;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Entities.Models.User, UserRegistrationDto>()
            .AfterMap((src, dest) => { dest.Password = Infrastructure.Common.Utility.Rijndael.Decrypt(src.PasswordHash); });
        CreateMap<UserRegistrationDto, Entities.Models.User>()
            .AfterMap((src, dest) => { dest.PasswordHash = Infrastructure.Common.Utility.Rijndael.Encrypt(src.Password); });

        CreateMap<PersonRequestDto, Entities.Models.ECommerce.Person>().ReverseMap();
        CreateMap<PersonResponseDto, Entities.Models.ECommerce.Person>().ReverseMap();

        CreateMap<CityDto, Entities.Models.ECommerce.City>().ReverseMap();
        CreateMap<CommentTypeDto, Entities.Models.ECommerce.CommentType>().ReverseMap();

        CreateMap<PersonTypeDto, Entities.Models.ECommerce.PersonType>().ReverseMap();

        CreateMap<RoleDto, Entities.Models.ECommerce.Role>().ReverseMap();
        CreateMap<StateDto, Entities.Models.ECommerce.State>().ReverseMap();

        CreateMap<SmsVerificationCodeHistoryDto, Entities.Models.ECommerce.SmsVerificationCodeHistory>().ReverseMap();

        CreateMap<FileArchiveModel, Entities.Models.ECommerce.File>().ReverseMap();

        CreateMap<ECommerceUserDto, Entities.Models.ECommerce.User>().ReverseMap();
        CreateMap<RoleDto, Entities.Models.ECommerce.Role>().ReverseMap();
        CreateMap<UserRoleDto, Entities.Models.ECommerce.UserRole>().ReverseMap();

        CreateMap<CommentRequestDto, Entities.Models.ECommerce.Comment>().ReverseMap();
        CreateMap<CommentResponseDto, Entities.Models.ECommerce.Comment>().ReverseMap();
        CreateMap<CommentFilterRequestDto, Entities.Models.ECommerce.Comment>().ReverseMap();

        CreateMap<PermissionDto, Entities.Models.ECommerce.Permission>().ReverseMap();

        CreateMap<MessageRequestDto, Entities.Models.ECommerce.Message>().ReverseMap();
        CreateMap<MessageResponseDto, Entities.Models.ECommerce.Message>().ReverseMap();

        CreateMap<MessageTypeDto, Entities.Models.ECommerce.MessageType>().ReverseMap();

        CreateMap<PermissionDtoDocument, PermissionDto>().ReverseMap();

        CreateMap<ProblemReportRequestDto, Entities.Models.ECommerce.ProblemReport>().ReverseMap();
        CreateMap<ProblemReportResponseDto, Entities.Models.ECommerce.ProblemReport>().ReverseMap();

        CreateMap<ProblemReportTypeDto, Entities.Models.ECommerce.ProblemReportType>().ReverseMap();
        CreateMap<ReportTypeDto, Entities.Models.ECommerce.ReportType>().ReverseMap();

        CreateMap<FileEntityTypeDto, Entities.Models.ECommerce.FileEntityType>().ReverseMap();


        CreateMap<ProductRequestDto, Entities.Models.ECommerce.Product>().ReverseMap();
        CreateMap<ProductResponseDto, Entities.Models.ECommerce.Product>().ReverseMap();

        CreateMap<FactorRequestDto, Entities.Models.ECommerce.Factor>().ReverseMap();
        CreateMap<FactorResponseDto, Entities.Models.ECommerce.Factor>().ReverseMap();

        CreateMap<FactorDetailRequestDto, Entities.Models.ECommerce.FactorDetail>().ReverseMap();
        CreateMap<FactorDetailResponseDto, Entities.Models.ECommerce.FactorDetail>().ReverseMap();
    }
}
