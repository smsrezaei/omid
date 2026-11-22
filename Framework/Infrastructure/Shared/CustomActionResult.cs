using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared;

public class CustomActionResult<T>
{
    public bool IsSuccess { get; set; } = true;
    public decimal ResponseType { get; set; } = 200;
    public string ResponseDesc { get; set; }
    public T Data { get; set; }
    public string StackTrace { get; set; }
    public long Total { get; set; } = 0;
}
public class CustomActionResult
{
    public bool IsSuccess { get; set; } = true;
    public decimal ResponseType { get; set; } = 200; 
    public string ResponseDesc { get; set; }
    public string StackTrace { get; set; }
    public long Total { get; set; } = 0;
}