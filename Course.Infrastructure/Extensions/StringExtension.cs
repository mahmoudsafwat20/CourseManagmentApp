using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Infrastructure.Extensions
{
    public static class StringExtension
    {
        public static string StringFormat(this string str)
        {
            return str.ToLower().Replace(" ", "");
        }
    }
}
