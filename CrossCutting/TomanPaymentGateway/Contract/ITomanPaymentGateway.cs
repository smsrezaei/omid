using Infrastructure.Contracts.Payment;
using Infrastructure.Contracts.Payment.Model;
using TomanPaymentGateway.Model;

namespace TomanPaymentGateway.Contract;

public interface ITomanPaymentGateway : IPaymentGateway<
         TomanCredentialResponse,
         TomanCredentialRequest,
         TomanTransactionResponse,
         TomanTransactionRequest,
         TomanVerifyResponse,
         TomanVerifyRequest>
{
}
