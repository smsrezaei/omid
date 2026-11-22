using Infrastructure.Contracts.Payment;
using SadadPaymentGateway.Model;

namespace SadadPaymentGateway.Contract;

public interface ISadadPaymentGateway : IPaymentGateway<
         SadadCredentialResponse,
         SadadCredentialRequest,
         SadadTransactionResponse,
         SadadTransactionRequest,
         SadadVerifyResponse,
         SadadVerifyRequest>
{
}
