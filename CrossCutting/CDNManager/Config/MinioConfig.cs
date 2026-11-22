using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CDNManager.Config;

public class MinioConfig
{
    public string EndPoint  {get; set; }
    public string AccessKey  {get; set; }
    public string SecretKey { get; set; }
}
