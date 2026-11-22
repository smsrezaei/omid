using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagfaSMSSender.Config;

public class MagfaConfiguration
{
    public string EndPointUrl { get; set; }
    public string Username { get; set;}
    public string Password { get; set;}
    public string Number { get; set;}
    public string Template { get; set;}
}
