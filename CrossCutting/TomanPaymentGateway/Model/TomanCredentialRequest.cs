using Infrastructure.Contracts.Payment.Model;

namespace TomanPaymentGateway.Model;

public class TomanCredentialRequest : TCredentialRequest
{
    public string Scope { get; set; }
    public string Grant_type { get; set; } = "password";
    public string Client_secret { get; set; }
    public string Client_id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}