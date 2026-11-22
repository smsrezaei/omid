namespace Infrastructure.Contracts.Payment.Model;

public class TomanTransactionResponse : TTransactionResponse
{
    public string Uuid { get; set; }
    public int Tracker_id { get; set; }
}