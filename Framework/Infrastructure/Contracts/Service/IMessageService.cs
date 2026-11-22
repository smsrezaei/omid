using Infrastructure.Shared.Dto.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface IMessageService
{
    public Task<Tuple<List<MessageResponseDto>, long>> Get(int pageNo, int pageCount);
    public Task<MessageResponseDto> GetById(long id);
    public Task<Tuple<MessageResponseDto, long>> GetByMessageType(long id);
    public Task<MessageResponseDto> Create(MessageRequestDto model);
    public Task<MessageResponseDto> Update(MessageRequestDto model);
    public Task<MessageResponseDto> Delete(MessageRequestDto model);
    public Task Patch(string propertyName, object value, long id);
}
