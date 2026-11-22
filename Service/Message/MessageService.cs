using AutoMapper;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Message;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.ECommerce.UnitOfWork;

namespace Service.Message;

public class MessageService : IMessageService
{
    private readonly IECommerceUnitOfWork _BiUnitOfWork;
    private readonly IMapper _mapper;

    public MessageService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
    {
        _BiUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
    }

    public async Task<Tuple<List<MessageResponseDto>, long>> Get(int pageNo, int pageCount)
    {
        return new Tuple<List<MessageResponseDto>, long>
            (
            _mapper.Map<List<MessageResponseDto>>(
            _BiUnitOfWork.MessageRepository.FindAll().OrderByDescending(x=>x.Id).Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            _BiUnitOfWork.MessageRepository.FindAll().Count());
    }
    public async Task<MessageResponseDto> GetById(long id)
    {
        return _mapper.Map<MessageResponseDto>(
             await _BiUnitOfWork.MessageRepository.Find(id));
    }
    public async Task<Tuple<MessageResponseDto, long>> GetByMessageType(long id)
    {
        return new Tuple<MessageResponseDto, long>
            (
            _mapper.Map<MessageResponseDto>(
             _BiUnitOfWork.MessageRepository.FindByCondition(x => x.MessageTypeId == id).OrderByDescending(x => x.Id).ToList())
            ,
            _BiUnitOfWork.MessageRepository.FindByCondition(x => x.MessageTypeId == id).Count()
            );
    }
    public async Task<MessageResponseDto> Create(MessageRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Message>(model);
        _BiUnitOfWork.MessageRepository.Create(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<MessageResponseDto>(entity);
    }
    public async Task<MessageResponseDto> Update(MessageRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Message>(model);
        _BiUnitOfWork.MessageRepository.Update(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<MessageResponseDto>(entity);
    }
    public async Task<MessageResponseDto> Delete(MessageRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Message>(model);
        _BiUnitOfWork.MessageRepository.Delete(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<MessageResponseDto>(entity);
    }
    public async Task Patch(string propertyName, object value, long id)
    {
        var entry = (_BiUnitOfWork.GetDbContext() as ECommerceContext).Messages.FirstOrDefault(x => x.Id == id);
        Type t = _BiUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).Metadata.ClrType;
        var newValue = ChangeTypeUtility.ChangeType(value, t);
        _BiUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).CurrentValue = newValue;
        _BiUnitOfWork.GetDbContext().Entry(entry).State = EntityState.Modified;
        await _BiUnitOfWork.Save();
    }
}
