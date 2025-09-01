using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example_03
{
    internal static class FiltersOfList
    {
        //Numbers[i] % 3 == 0
        public static bool CheckOdd(int Number)
        {
            return Number % 3 == 0;
        }

        //Numbers[i] % 2 == 0

        public static bool CheckEven(int Number)
        {
            return Number % 2 == 0;
        }

        public static bool CheckLengthOfString(string? str)
        {
            return str?.Length > 4;
        }

        public static bool CheckLengthOfString02(string? str)
        {
            return str?.Length < 4;
        }

    }
}
