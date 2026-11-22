using Entities.Models.ECommerce;
using Infrastructure.Common;
using Infrastructure.Contracts;
using Repository.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ECommerce;


public class CityRepository : RepositoryBase<Entities.Models.ECommerce.City, ECommerceContext>, ICityRepository { public CityRepository(ECommerceContext context) : base(context) { } }
public class CommentRepository : RepositoryBase<Entities.Models.ECommerce.Comment, ECommerceContext>, ICommentRepository { public CommentRepository(ECommerceContext context) : base(context) { } }
public class CommentTypeRepository : RepositoryBase<Entities.Models.ECommerce.CommentType, ECommerceContext>, ICommentTypeRepository { public CommentTypeRepository(ECommerceContext context) : base(context) { } }
public class FileRepository : RepositoryBase<Entities.Models.ECommerce.File, ECommerceContext>, IFileRepository { public FileRepository(ECommerceContext context) : base(context) { } }
public class FileEntityTypeRepository : RepositoryBase<Entities.Models.ECommerce.FileEntityType, ECommerceContext>, IFileEntityTypeRepository { public FileEntityTypeRepository(ECommerceContext context) : base(context) { } }
public class LastLoginRepository : RepositoryBase<Entities.Models.ECommerce.LastLogin, ECommerceContext>, ILastLoginRepository { public LastLoginRepository(ECommerceContext context) : base(context) { } }
public class MessageRepository : RepositoryBase<Entities.Models.ECommerce.Message, ECommerceContext>, IMessageRepository { public MessageRepository(ECommerceContext context) : base(context) { } }
public class MessageTypeRepository : RepositoryBase<Entities.Models.ECommerce.MessageType, ECommerceContext>, IMessageTypeRepository { public MessageTypeRepository(ECommerceContext context) : base(context) { } }
public class PermissionRepository : RepositoryBase<Entities.Models.ECommerce.Permission, ECommerceContext>, IPermissionRepository { public PermissionRepository(ECommerceContext context) : base(context) { } }
public class PersonRepository : RepositoryBase<Entities.Models.ECommerce.Person, ECommerceContext>, IPersonRepository { public PersonRepository(ECommerceContext context) : base(context) { } }
public class PersonTypeRepository : RepositoryBase<Entities.Models.ECommerce.PersonType, ECommerceContext>, IPersonTypeRepository { public PersonTypeRepository(ECommerceContext context) : base(context) { } }
public class ProblemReportRepository : RepositoryBase<Entities.Models.ECommerce.ProblemReport, ECommerceContext>, IProblemReportRepository { public ProblemReportRepository(ECommerceContext context) : base(context) { } }
public class ReportTypeRepository : RepositoryBase<Entities.Models.ECommerce.ReportType, ECommerceContext>, IReportTypeRepository { public ReportTypeRepository(ECommerceContext context) : base(context) { } }
public class ProblemReportTypeRepository : RepositoryBase<Entities.Models.ECommerce.ProblemReportType, ECommerceContext>, IProblemReportTypeRepository { public ProblemReportTypeRepository(ECommerceContext context) : base(context) { } }
public class RoleRepository : RepositoryBase<Entities.Models.ECommerce.Role, ECommerceContext>, IRoleRepository { public RoleRepository(ECommerceContext context) : base(context) { } }
public class RoleClaimRepository : RepositoryBase<Entities.Models.ECommerce.RoleClaim, ECommerceContext>, IRoleClaimRepository { public RoleClaimRepository(ECommerceContext context) : base(context) { } }
public class SmsVerificationCodeHistoryRepository : RepositoryBase<Entities.Models.ECommerce.SmsVerificationCodeHistory, ECommerceContext>, ISmsVerificationCodeHistoryRepository { public SmsVerificationCodeHistoryRepository(ECommerceContext context) : base(context) { } }
public class StateRepository : RepositoryBase<Entities.Models.ECommerce.State, ECommerceContext>, IStateRepository { public StateRepository(ECommerceContext context) : base(context) { } }
public class UserRepository : RepositoryBase<Entities.Models.ECommerce.User, ECommerceContext>, IUserRepository { public UserRepository(ECommerceContext context) : base(context) { } }
public class UserRoleRepository : RepositoryBase<Entities.Models.ECommerce.UserRole, ECommerceContext>, IUserRoleRepository { public UserRoleRepository(ECommerceContext context) : base(context) { } }
public class ProductRepository : RepositoryBase<Entities.Models.ECommerce.Product, ECommerceContext>, IProductRepository { public ProductRepository(ECommerceContext context) : base(context) { } }
public class FactorRepository : RepositoryBase<Entities.Models.ECommerce.Factor, ECommerceContext>, IFactorRepository { public FactorRepository(ECommerceContext context) : base(context) { } }
public class FactorDetailRepository : RepositoryBase<Entities.Models.ECommerce.FactorDetail, ECommerceContext>, IFactorDetailRepository { public FactorDetailRepository(ECommerceContext context) : base(context) { } }