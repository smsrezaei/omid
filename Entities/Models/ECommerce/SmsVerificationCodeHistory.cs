using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class SmsVerificationCodeHistory
{
    public long Id { get; set; }

    public long PhoneNumber { get; set; }

    public long VerificationCode { get; set; }

    public DateTimeOffset CreatedDate { get; set; }
}
