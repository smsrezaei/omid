using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Payment.Mellat;

public interface IMellatPaymentGateway
{
    public Task<string> TransactionRequest(string userName, long mobileNo, decimal amount, long orderId, string additionalData);
    public Task<bool> TransactionVerify(long SaleOrderId, string SaleRefrenceId);
}
