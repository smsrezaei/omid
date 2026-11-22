namespace Infrastructure.Contracts.Payment.Model;

public class TomanTransactionRequest : TTransactionRequest
{
    public string Uuid { get; set; }
    public long Toman_wage { get; set; } = 0;
    public long Shaparak_wage { get; set; } = 0;
    public bool Check_national_id { get; set; } = false;
    public string Created_at { get; set; } = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'");
    public string Verified_at { get; set; } = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'");
    public int Status { get; set; } = 3;
    public string Psp { get; set; } = "SEP"; 
    public string Terminal_number { get; set; } 
    public string Callback_url { get; set; }
    public decimal Amount { get; set; }
}