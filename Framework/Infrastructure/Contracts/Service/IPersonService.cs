using Infrastructure.Shared.Dto.Person;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface IPersonService : IGenericService<PersonRequestDto, PersonResponseDto>
{
    public Task<PersonResponseDto> GetByUserId(long id);
    public Task<List<PersonResponseDto>> GetByPhoneNumber(string phoneNumber);
    public Task<Tuple<List<PersonResponseDto>, long>> GetDeletedPerson(int pageNo, int pageCount);
    public Task<PersonResponseDto> UpdateRegistrationInfo(UpdateRegistrationInfoRequestDto model);
}
