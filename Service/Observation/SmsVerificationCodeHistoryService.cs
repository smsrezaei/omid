using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Observation;
using Repository.ECommerce.UnitOfWork;

namespace Service.Observation
{
    public class SmsVerificationCodeHistoryService : ISmsVerificationCodeHistoryService
    {
        private readonly IECommerceUnitOfWork _BiUnitOfWork;
        private readonly IMapper _mapper;

        public SmsVerificationCodeHistoryService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
        {
            _BiUnitOfWork = BiUnitOfWork;
            _mapper = mapper;
        }

        public async Task<SmsVerificationCodeHistoryDto> GetById(long phoneNumber)
        {
            var result  =  _mapper.Map<SmsVerificationCodeHistoryDto>(
                _BiUnitOfWork.SmsVerificationCodeHistoryRepository.FindAll()
                .Where(x=>x.PhoneNumber==phoneNumber).OrderBy(x=>x.Id).LastOrDefault());
            if (result != null && result.CreatedDate.UtcDateTime > DateTime.Now.AddMinutes(-5))
                return result;
            else
                return null; 
        }
        public async Task<SmsVerificationCodeHistoryDto> Create(SmsVerificationCodeHistoryDto model)
        {
            var entity = _mapper.Map<Entities.Models.ECommerce.SmsVerificationCodeHistory>(model);
            _BiUnitOfWork.SmsVerificationCodeHistoryRepository.Create(entity);
            await _BiUnitOfWork.Save();
            return _mapper.Map<SmsVerificationCodeHistoryDto>(entity);
        }
    }
}
