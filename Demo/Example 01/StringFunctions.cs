using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example_01
{
    internal static class StringFunctions
    {
        public static int GetCountOfUppercaseChar(string? str)
        {
            int Count = 0;
            if ((!string.IsNullOrWhiteSpace(str)))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsUpper(str[i]))
                    {
                        Count++;
                    }
                }
            }

            return Count;
        }


        public static int GetCountOfLowercaseChar(string? str)
        {
            int Count = 0;
            if ((!string.IsNullOrWhiteSpace(str)))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsLower(str[i]))
                    {
                        Count++;
                    }
                }
            }

            return Count;
        }






    }
}
