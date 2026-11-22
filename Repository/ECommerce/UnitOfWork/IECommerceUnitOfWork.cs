using Entities.Models.ECommerce;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ECommerce.UnitOfWork;

public interface IECommerceUnitOfWork
{
    ICommentRepository CommentRepository2 { get; }

    IProductRepository ProductRepository { get; }
    IFactorRepository FactorRepository { get; }
    IFactorDetailRepository FactorDetailRepository { get; }
    ICityRepository CityRepository { get; }
    ICommentRepository CommentRepository { get; }
    ICommentTypeRepository CommentTypeRepository { get; }
    IFileRepository FileRepository { get; }
    IFileEntityTypeRepository FileEntityTypeRepository { get; }
    ILastLoginRepository LastLoginRepository { get; }
    IMessageRepository MessageRepository { get; }
    IMessageTypeRepository MessageTypeRepository { get; }
    IPermissionRepository PermissionRepository { get; }
    IPersonRepository PersonRepository { get; }
    IPersonTypeRepository PersonTypeRepository { get; }
    IProblemReportRepository ProblemReportRepository { get; }
    IReportTypeRepository ReportTypeRepository { get; }
    IProblemReportTypeRepository ProblemReportTypeRepository { get; }
    IRoleRepository RoleRepository { get; }
    IRoleClaimRepository RoleClaimRepository { get; }
    ISmsVerificationCodeHistoryRepository SmsVerificationCodeHistoryRepository { get; }
    IStateRepository StateRepository { get; }
    IUserRepository UserRepository { get; }
    IUserRoleRepository UserRoleRepository { get; }
    Task<int> Save(CancellationToken token = default);
    DbContext GetDbContext();
}
