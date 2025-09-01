using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Example_02
{

    public delegate bool SortingStrategyFuncyDelegate<T>(T a, T b);



    internal class SortingAlgorithm<T>
    {

        public static void BubbleSort(T []? Arr , SortingStrategyFuncyDelegate<T> sortingStrategy )
        {
            if (Arr?.Length > 0 && sortingStrategy is not null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    for (int j = 0; j < Arr.Length -1 -i; j++)
                    {
                        // if (Arr[j] > Arr[j+1])
                        if (sortingStrategy.Invoke( Arr[j] , Arr[j+1] ))
                        {
                            Swap(ref Arr[j], ref Arr[j + 1]); 
                        }
                    }
                }
            }
        }

=

        private static void Swap(ref T v1, ref T v2)
        {
            T Temp = v1;
            v1 = v2;
            v2 = Temp;
        }
    }
}
