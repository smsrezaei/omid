using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common.Utility;

public static class RandomCode
{
    const string Letters = "12346789ABCDEFGHJKLMNPRTUVWXYZ";
    public static string GenerateRandomCode(int length)
    {
        Random rand = new Random();
        int maxRand = Letters.Length - 1;
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < length; i++)
        {
            int index = rand.Next(maxRand);
            sb.Append(Letters[index]);
        }
        return sb.ToString();
    }
}
