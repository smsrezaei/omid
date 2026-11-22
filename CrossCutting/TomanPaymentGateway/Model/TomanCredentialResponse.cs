namespace Infrastructure.Contracts.Payment.Model;

public class TomanCredentialResponse : TCredentialResponse
{
    public string Access_token { get; set; }
    public long Expires_in { get; set; }
    public string Token_type { get; set; }
    public string Scope { get; set; }
    public string Refresh_token { get; set; }
}