using Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.User;

public interface IUserRepository : IRepositoryBase<Entities.Models.User, RepositoryContext>
{
}
