using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared
{
    public class CurrentUser
    {
        public long UserId { get; set; }
        public string UserGuid { get; set; }
        public string UserName { get; set; }
        public string Roles { get; set; }
        public string JwtToken { get; set; }
        public string EwanoId { get; set; }
    }
}
//        public string EwanoToken { get; set; }
//        public string EwanoRefreshToken { get; set; }