using Infrastructure.Shared.Dto.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.DapperRepository;

public interface ISearchDapperRepository
{
    public Task<List<SearchResponseDto>> GetSearchItems(string searchText);
}
