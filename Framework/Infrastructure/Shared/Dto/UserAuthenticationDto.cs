using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Shared.Dto;

public class UserAuthenticationDto
{
	[Required(ErrorMessage = "User name is required")]
	public string? UserName { get; init; }
	[Required(ErrorMessage = "Password name is required")]
	public string? Password { get; init; }
}
public class UserAuthenticationOTPDto
{
    [Required(ErrorMessage = "User name is required")]
    public string UserName { get; init; }
    public long VerificationCode { get; set; }
    [Required(ErrorMessage = "Password name is required")]
    public string? Password { get; init; }
}
