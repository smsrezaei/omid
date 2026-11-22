
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Person;

//[Newtonsoft.Json.JsonIgnore]
//[System.Text.Json.Serialization.JsonIgnore]
public class PersonRequestDto
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Family { get; set; }

    public string? NationalCode { get; set; } = null!;

    public string? Email { get; set; }

    public long PersonTypeId { get; set; } = 1;

    public long UserId { get; set; }

    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    public long? Picture { get; set; }

    public string? Address { get; set; }

    public string? WebSite { get; set; }

    public int Gender { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public long CreatedUser { get; set; }

    public DateTimeOffset? BirthDate { get; set; }

    public long? EducationLevelId { get; set; }

    public long? MajorFieldId { get; set; }

    public long? UniversityId { get; set; }

    public DateTimeOffset? UpdatedDate { get; set; }

    public long? UpdatedUser { get; set; }

    public DateTimeOffset? DeletedDate { get; set; }

    public long? DeletedUser { get; set; }

    public bool? IsActive { get; set; }

    public decimal? CityId { get; set; }
    public string? PictureUrl { get; set; }
    public string? EnName { get; set; }
    public string? EnFamily { get; set; }
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }
    public long? JobPostTypeId { get; set; }
    public string? MajorFieldOrientation { get; set; }
    public string? ResumeUrl { get; set; }
    public bool? IsComplete { get; set; }
    public bool? IsJobSeeker { get; set; }
    public long? FundametalId { get; set; }
    public long? GradeId { get; set; }
    public long? FieldId { get; set; }
    public string? StudentNumber { get; set; }


}
