namespace Infrastructure.Contracts.Payment.Model;

public class JibitTransactionRequest : TTransactionRequest
{
    public string CardNumber { get; set; }
}