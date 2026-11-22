using Infrastructure.Shared.Dto.Observation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface ISmsVerificationCodeHistoryService
{
    public Task<SmsVerificationCodeHistoryDto> GetById(long phoneNumber);
    public Task<SmsVerificationCodeHistoryDto> Create(SmsVerificationCodeHistoryDto model);
}
