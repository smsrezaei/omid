using Infrastructure.Shared.Dto.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface ISearchservice
{
    public Task<Tuple<List<SearchResponseDto>, long>> GetSearchItems(string searchText);
}
