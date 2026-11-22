using Infrastructure.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.User.UnitOfWork;

public class UserUnitOfWork : BaseUnitOfWork<RepositoryContext>, IUserUnitOfWork
{
    private IUserRepository _userRepository;
    public UserUnitOfWork(RepositoryContext context) : base(context)
    {
    }


    public IUserRepository UserRepository
    {
        get
        {
            if (_userRepository == null)
            {
                _userRepository = new UserRepository(context);
            }

            return _userRepository;
        }
    }
}
