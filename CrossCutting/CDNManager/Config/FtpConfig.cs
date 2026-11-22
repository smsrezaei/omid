using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDNManager.Config;

public class FtpConfig
{
    public string FtpAddress { get; set; }
    public int FtpPort { get; set; }
    public string FtpUser { get; set; }
    public string FtpPass { get; set; }
    public string FtpProtocol { get; set; }
    public string ArchiveFtpFolder { get; set; }
    public string LandingURL { get; set; }
}
