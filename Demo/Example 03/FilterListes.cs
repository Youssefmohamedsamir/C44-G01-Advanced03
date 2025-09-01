using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example_03
{
    public delegate bool FilterDelegate<T>(T N);
    internal static class FilterListes
    {
        public static List<T> FindElement<T>(List<T> Numbers , FilterDelegate<T>? filter)
        {
         List<T> Result = new List<T>();

            if (Numbers?.Count > 0 && filter is not null)
            {
                for (int i = 0; i < Numbers.Count; i++)
                {
                    if (filter(Numbers[i]))
                    {
                        Result.Add(Numbers[i]); 
                    }
                }
            }

            return Result;


        }

        //public static List<int> FindEvenNumbers(List<int> Numbers)
        //{
        //    List<int> Result = new List<int>();

        //    if (Numbers?.Count > 0)
        //    {
        //        for (int i = 0; i < Numbers.Count; i++)
        //        {
        //            if (Numbers[i] % 2 == 0)
        //            {
        //                Result.Add(Numbers[i]);
        //            }
        //        }
        //    }

        //    return Result;


        //}



    }
}
