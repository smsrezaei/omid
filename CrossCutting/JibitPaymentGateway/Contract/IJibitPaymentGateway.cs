using Infrastructure.Contracts.Payment;
using Infrastructure.Contracts.Payment.Model;
using JibitPaymentGateway.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JibitPaymentGateway.Contract;

public interface IJibitPaymentGateway : IPaymentGateway<
         JibitCredentialResponse,
         JibitCredentialRequest,
         JibitTransactionResponse,
         JibitTransactionRequest,
         JibitVerifyResponse,
         JibitVerifyRequest>
{
    //public Task<JibitCredentialResponse> GetCredentionalAsync(JibitCredentialRequest credentionalRequest);
    //public Task<JibitTransactionResponse> TransactionRequestAsync(JibitTransactionRequest transactionRequest);
    //public Task<JibitVerifyResponse> VerifyRequestAsync(JibitVerifyRequest verifyRequest);
}
