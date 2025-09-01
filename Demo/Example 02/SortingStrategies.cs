using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example_02
{
    internal class SortingStrategies
    {
     
        public static bool CompareGreater(int x , int y)
        {
            return x > y;
        }

        public static bool CompareLess(int x, int y)
        {
            return x < y;
        }

        public static bool SortStringAsce(string? x , string? y)
        {
            return x?.Length > y?.Length;
        }

        public static bool SortStringDesc(string? x, string? y)
        {
            return x?.Length < y?.Length;
        }



    }
}
