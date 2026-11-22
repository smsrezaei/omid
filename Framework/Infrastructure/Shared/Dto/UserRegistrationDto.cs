
using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Shared.Dto;

public class UserRegistrationDto
{
 //   [Newtonsoft.Json.JsonIgnore]
	//[System.Text.Json.Serialization.JsonIgnore]
    public string Id { get; init; }
    public string? FirstName { get; init; }
	public string? LastName { get; init; }
	[Required(ErrorMessage = "Username is required")]
	public string? UserName { get; init; }
	[Required(ErrorMessage = "Password is required")]
	public string? Password { get; set; }
	[Newtonsoft.Json.JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? PasswordHash { get; set; }
    public string? Email { get; init; }
	public string? PhoneNumber { get; init; }
    public int Gender { get; set; }
    public long? FundametalId { get; set; }
    public long? GradeId { get; set; }
    public long? FieldId { get; set; }

    public ICollection<string>? Roles { get; init; }
}
