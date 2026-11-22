using Infrastructure.Common;
using Infrastructure.Contracts.Service;
using Repository.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ECommerce.UnitOfWork;

public class ECommerceUnitOfWork : BaseUnitOfWork<ECommerceContext>, IECommerceUnitOfWork
{
    private Lazy<ICommentRepository> _commentRepository2;

    private IProductRepository _productRepository;
    private IFactorRepository _factorRepository;
    private IFactorDetailRepository _factorDetailRepository;
    private ICityRepository _cityRepository;
    private ICommentRepository _commentRepository;
    private ICommentTypeRepository _commentTypeRepository;

    private IFileRepository _fileRepository;
    private IFileEntityTypeRepository _fileEntityTypeRepository;

    private ILastLoginRepository _lastLoginRepository;

    private IMessageRepository _messageRepository;
    private IMessageTypeRepository _messageTypeRepository;

    private IPermissionRepository _permissionRepository;
    private IPersonRepository _personRepository;
    private IPersonTypeRepository _personTypeRepository;
    private IProblemReportRepository _problemReporRepository;
    private IReportTypeRepository _reportTypeRepository;
    private IProblemReportTypeRepository _problemReportTypeRepository;

    private IRoleRepository _roleRepository;
    private IRoleClaimRepository _roleClaimRepository;
    private ISmsVerificationCodeHistoryRepository _smsVerificationCodeHistoryRepository;

    private IStateRepository _stateRepository;

    private IUserRepository _userRepository;
    private IUserRoleRepository _userRoleRepository;

    public ECommerceUnitOfWork(ECommerceContext context) : base(context)
    {
        _commentRepository2 = new Lazy<ICommentRepository>(() => new CommentRepository(context));
    }

    public ICommentRepository CommentRepository2 => _commentRepository2.Value;

    public IProductRepository ProductRepository { get { if (_productRepository == null) { _productRepository = new ProductRepository(context); } return _productRepository; } }
    public IFactorRepository FactorRepository { get { if (_factorRepository == null) { _factorRepository = new FactorRepository(context); } return _factorRepository; } }
    public IFactorDetailRepository FactorDetailRepository { get { if (_factorDetailRepository == null) { _factorDetailRepository = new FactorDetailRepository(context); } return _factorDetailRepository; } }
    public ICityRepository CityRepository { get { if (_cityRepository == null) { _cityRepository = new CityRepository(context); } return _cityRepository; } }
    public ICommentRepository CommentRepository { get { if (_commentRepository == null) { _commentRepository = new CommentRepository(context); } return _commentRepository; } }
    public ICommentTypeRepository CommentTypeRepository { get { if (_commentTypeRepository == null) { _commentTypeRepository = new CommentTypeRepository(context); } return _commentTypeRepository; } }
    public IFileRepository FileRepository { get { if (_fileRepository == null) { _fileRepository = new FileRepository(context); } return _fileRepository; } }
    public IFileEntityTypeRepository FileEntityTypeRepository { get { if (_fileEntityTypeRepository == null) { _fileEntityTypeRepository = new FileEntityTypeRepository(context); } return _fileEntityTypeRepository; } }
    public ILastLoginRepository LastLoginRepository { get { if (_lastLoginRepository == null) { _lastLoginRepository = new LastLoginRepository(context); } return _lastLoginRepository; } }
    public IMessageRepository MessageRepository { get { if (_messageRepository == null) { _messageRepository = new MessageRepository(context); } return _messageRepository; } }
    public IMessageTypeRepository MessageTypeRepository { get { if (_messageTypeRepository == null) { _messageTypeRepository = new MessageTypeRepository(context); } return _messageTypeRepository; } }
    public IPermissionRepository PermissionRepository { get { if (_permissionRepository == null) { _permissionRepository = new PermissionRepository(context); } return _permissionRepository; } }
    public IPersonRepository PersonRepository { get { if (_personRepository == null) { _personRepository = new PersonRepository(context); } return _personRepository; } }
    public IPersonTypeRepository PersonTypeRepository { get { if (_personTypeRepository == null) { _personTypeRepository = new PersonTypeRepository(context); } return _personTypeRepository; } }
    public IProblemReportRepository ProblemReportRepository { get { if (_problemReporRepository == null) { _problemReporRepository = new ProblemReportRepository(context); } return _problemReporRepository; } }
    public IReportTypeRepository ReportTypeRepository { get { if (_reportTypeRepository == null) { _reportTypeRepository = new ReportTypeRepository(context); } return _reportTypeRepository; } }
    public IProblemReportTypeRepository ProblemReportTypeRepository { get { if (_problemReportTypeRepository == null) { _problemReportTypeRepository = new ProblemReportTypeRepository(context); } return _problemReportTypeRepository; } }
    public IRoleRepository RoleRepository { get { if (_roleRepository == null) { _roleRepository = new RoleRepository(context); } return _roleRepository; } }
    public IRoleClaimRepository RoleClaimRepository { get { if (_roleClaimRepository == null) { _roleClaimRepository = new RoleClaimRepository(context); } return _roleClaimRepository; } }
    public ISmsVerificationCodeHistoryRepository SmsVerificationCodeHistoryRepository { get { if (_smsVerificationCodeHistoryRepository == null) { _smsVerificationCodeHistoryRepository = new SmsVerificationCodeHistoryRepository(context); } return _smsVerificationCodeHistoryRepository; } }
    public IStateRepository StateRepository { get { if (_stateRepository == null) { _stateRepository = new StateRepository(context); } return _stateRepository; } }
    public IUserRepository UserRepository { get { if (_userRepository == null) { _userRepository = new UserRepository(context); } return _userRepository; } }
    public IUserRoleRepository UserRoleRepository { get { if (_userRoleRepository == null) { _userRoleRepository = new UserRoleRepository(context); } return _userRoleRepository; } }
}
