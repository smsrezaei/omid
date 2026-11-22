using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class Person : BaseEntity
{
    //public long Id { get; set; }

    public string? Name { get; set; }

    public string? Family { get; set; }

    public string? NationalCode { get; set; }

    public string? Email { get; set; }

    public long PersonTypeId { get; set; }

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

    public bool IsActive { get; set; }

    public decimal? CityId { get; set; }

    public string? PictureUrl { get; set; }

    public string? EnName { get; set; }

    public string? EnFamily { get; set; }

    public string? CompanyName { get; set; }

    public string? JobTitle { get; set; }

    public long? JobPostTypeId { get; set; }

    public long? CompanyId { get; set; }

    public string? MajorFieldOrientation { get; set; }

    public string? ResumeUrl { get; set; }

    public bool? IsComplete { get; set; }

    public bool? IsJobSeeker { get; set; }

    public long? FundametalId { get; set; }

    public long? GradeId { get; set; }

    public long? FieldId { get; set; }

    public string? StudentNumber { get; set; }

    public virtual City? City { get; set; }

    public virtual PersonType PersonType { get; set; } = null!;
}
