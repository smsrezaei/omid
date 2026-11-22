using Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ECommerce;

public interface ICityRepository : IRepositoryBase<Entities.Models.ECommerce.City, ECommerceContext> { }
public interface ICommentRepository : IRepositoryBase<Entities.Models.ECommerce.Comment, ECommerceContext> { }
public interface ICommentTypeRepository : IRepositoryBase<Entities.Models.ECommerce.CommentType, ECommerceContext> { }
public interface IFileRepository : IRepositoryBase<Entities.Models.ECommerce.File, ECommerceContext> { }
public interface IFileEntityTypeRepository : IRepositoryBase<Entities.Models.ECommerce.FileEntityType, ECommerceContext> { }
public interface ILastLoginRepository : IRepositoryBase<Entities.Models.ECommerce.LastLogin, ECommerceContext> { }
public interface IMessageRepository : IRepositoryBase<Entities.Models.ECommerce.Message, ECommerceContext> { }
public interface IMessageTypeRepository : IRepositoryBase<Entities.Models.ECommerce.MessageType, ECommerceContext> { }
public interface IPermissionRepository : IRepositoryBase<Entities.Models.ECommerce.Permission, ECommerceContext> { }
public interface IPersonRepository : IRepositoryBase<Entities.Models.ECommerce.Person, ECommerceContext> { }
public interface IPersonTypeRepository : IRepositoryBase<Entities.Models.ECommerce.PersonType, ECommerceContext> { }
public interface IProblemReportRepository : IRepositoryBase<Entities.Models.ECommerce.ProblemReport, ECommerceContext> { }
public interface IReportTypeRepository : IRepositoryBase<Entities.Models.ECommerce.ReportType, ECommerceContext> { }
public interface IProblemReportTypeRepository : IRepositoryBase<Entities.Models.ECommerce.ProblemReportType, ECommerceContext> { }
public interface IRoleRepository : IRepositoryBase<Entities.Models.ECommerce.Role, ECommerceContext> { }
public interface IRoleClaimRepository : IRepositoryBase<Entities.Models.ECommerce.RoleClaim, ECommerceContext> { }
public interface ISmsVerificationCodeHistoryRepository : IRepositoryBase<Entities.Models.ECommerce.SmsVerificationCodeHistory, ECommerceContext> { }
public interface IStateRepository : IRepositoryBase<Entities.Models.ECommerce.State, ECommerceContext> { }
public interface IUserRepository : IRepositoryBase<Entities.Models.ECommerce.User, ECommerceContext> { }
public interface IUserRoleRepository : IRepositoryBase<Entities.Models.ECommerce.UserRole, ECommerceContext> { }
public interface IProductRepository : IRepositoryBase<Entities.Models.ECommerce.Product, ECommerceContext> { }
public interface IFactorRepository : IRepositoryBase<Entities.Models.ECommerce.Factor, ECommerceContext> { }
public interface IFactorDetailRepository : IRepositoryBase<Entities.Models.ECommerce.FactorDetail, ECommerceContext> { }
