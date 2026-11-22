using Infrastructure.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.User;

public class UserRepository : RepositoryBase<Entities.Models.User, RepositoryContext>, IUserRepository
{
    public UserRepository(RepositoryContext context) : base(context)
    {

    }
}