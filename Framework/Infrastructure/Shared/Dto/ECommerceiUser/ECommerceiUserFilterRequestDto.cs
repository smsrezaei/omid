using Infrastructure.Shared.Dto.UserRole;

namespace Infrastructure.Shared.Dto.ECommerce;

public class ECommerceUserFilterRequestDto
{
    public long? Id { get; set; }
    public string? TinaUserId { get; set; } = null!;
    public bool? IsActive { get; set; }
    //
    public long? PersonId { get; set; }
    public string? PersonName { get; set; }
    public string? PersonFamily { get; set; }
    public string? PersonNationalCode { get; set; } = null!;
    public string? PersonEmail { get; set; }
    public long? PersonPersonTypeId { get; set; } = 1;
    public long? PersonUserId { get; set; }
    public string? PersonShortDescription { get; set; }
    public string? PersonDescription { get; set; }
    public long? PersonPicture { get; set; }
    public string? PersonAddress { get; set; }
    public string? PersonWebSite { get; set; }
    public int? PersonGender { get; set; }
    public string? PersonPhoneNumber { get; set; }
    public DateTimeOffset? PersonCreatedDate { get; set; }
    public DateTimeOffset? PersonCreatedDateFrom { get; set; }
    public DateTimeOffset? PersonCreatedDateTo { get; set; }

    public long PersonCreatedUser { get; set; }
    public DateTimeOffset? PersonBirthDate { get; set; }
    public long? PersonEducationLevelId { get; set; }
    public long? PersonMajorFieldId { get; set; }
    public long? PersonUniversityId { get; set; }
    public DateTimeOffset? PersonUpdatedDate { get; set; }
    public long? PersonUpdatedUser { get; set; }
    public DateTimeOffset? PersonDeletedDate { get; set; }
    public long? PersonDeletedUser { get; set; }
    public bool? PersonIsActive { get; set; }
    public decimal? PersonCityId { get; set; }
    public string? PersonPictureUrl { get; set; }
    public string? PersonEnName { get; set; }
    public string? PersonEnFamily { get; set; }
    public string? PersonCompanyName { get; set; }
    public string? PersonJobTitle { get; set; }
    public long? PersonJobPostTypeId { get; set; }
    public string? PersonMajorFieldOrientation { get; set; }
    public string? PersonResumeUrl { get; set; }
    public bool? PersonIsComplete { get; set; }
    public bool? PersonIsJobSeeker { get; set; }
    public long? PersonFundametalId { get; set; }
    public long? PersonGradeId { get; set; }
    public long? PersonFieldId { get; set; }
    //
    public List<UserRoleDto>? PersonRoles { get; set; }
    //

    public string? SortOrder { get; set; }
}
