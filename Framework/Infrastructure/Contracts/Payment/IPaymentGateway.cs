using Infrastructure.Contracts.Payment.Model;

namespace Infrastructure.Contracts.Payment;

public interface IPaymentGateway<TCredentialResponse, TCredentialRequest, TTransactionResponse, TTransactionRequest, TVerifyResponse, TVerifyRequest>
    where TCredentialResponse : class 
    where TCredentialRequest : class 
    where TTransactionResponse : class 
    where TTransactionRequest : class
    where TVerifyResponse : class 
    where TVerifyRequest : class
{
    public Task<TCredentialResponse> GetCredentionalAsync(TCredentialRequest credentionalRequest);
    public Task<TTransactionResponse> TransactionRequestAsync(TTransactionRequest transactionRequest);
    public Task<TVerifyResponse> VerifyRequestAsync(TVerifyRequest verifyRequest);
}
