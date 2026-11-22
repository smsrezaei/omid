using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MellatPaymentGateway.Config
{
    public class MellatServiceConfig
    {
        public string PgwSite { get; set; }
        public string CallBackUrl { get; set; }
        public string Portal { get; set; }
        public string Landing { get; set; }
        public long TerminalId { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public long PayerId { get; set; }
    }
}
