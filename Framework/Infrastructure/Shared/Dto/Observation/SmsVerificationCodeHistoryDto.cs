using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Observation
{
    public class SmsVerificationCodeHistoryDto
    {
        public long Id { get; set; }

        public long PhoneNumber { get; set; }

        public long VerificationCode { get; set; }

        public DateTimeOffset CreatedDate { get; set; }
    }
}
