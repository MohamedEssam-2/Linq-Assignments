using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq_task_2
{
    internal class Custom_Comparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (x == null || y == null)
                return false; 

           
            var sortedX = new string(x.OrderBy(c => c).ToArray());
            var sortedY = new string(y.OrderBy(c => c).ToArray());

            return sortedX == sortedY;
        }

        public int GetHashCode(string obj)
        {
            return new string(obj.OrderBy(c => c).ToArray()).GetHashCode();
        }
    }
}

