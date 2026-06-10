using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worker
{
    public static class Checknull
    {
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> items)
        {
            try
            {
                return items == null || !items.Any();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return true;
            }
        }
    }
}
