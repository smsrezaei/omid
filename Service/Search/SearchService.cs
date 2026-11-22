using AutoMapper;
using Infrastructure.Contracts.DapperRepository;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Search;
using Repository.ECommerce.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Search
{
    public class SearchService: ISearchservice
    {
        private readonly ISearchDapperRepository _searchdapperRepository;
        private readonly IECommerceUnitOfWork _BiUnitOfWork;
        private readonly IMapper _mapper;
        public SearchService(ISearchDapperRepository searchdapperRepository, IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
        {
            _searchdapperRepository = searchdapperRepository;
            _BiUnitOfWork = BiUnitOfWork;
            _mapper = mapper;
        }


        public async Task<Tuple<List<SearchResponseDto>, long>> GetSearchItems(string searchText)
        {
            var result = await _searchdapperRepository.GetSearchItems(searchText);
            return new Tuple<List<SearchResponseDto>, long>
                (
                 result
                 ,
                 result.Count());
        }

    }
}
