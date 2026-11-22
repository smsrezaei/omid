using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Person;

public class UpdateRegistrationInfoRequestDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Family { get; set; }
    public int Gender { get; set; }
    public bool IsComplete { get; set; }
    public long? FundametalId { get; set; }
    public long? GradeId { get; set; }
    public long? FieldId { get; set; }
}
