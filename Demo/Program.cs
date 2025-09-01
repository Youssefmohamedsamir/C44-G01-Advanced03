using Demo.Example_01;
using Demo.Example_02;
using Demo.Example_03;
using static Demo.Example_02.SortingAlgorithm;

namespace Demo
{
    internal class Program
    {

        public delegate int StringFuncDelegate(string? str);
        //New Delegate [Class]
        //Referance From This Delegate Refer To
        //One Function Or More [Pointer To Function]
        //This Function May Be Static Function or Non - Static Function
        //But Theses Function Must Be With Same Signature Of Delegatr
        //Parameter List - Return Type
        //Regardless Of Function Name And Access Modifier


        //public static void Print()
        //{
        //    Console.WriteLine("Hello");
        //}


        static void Main(string[] args)
        {
            #region Example 01

            // // int x = 10;

            // // x = Program.Print(); //Invalid

            // // Step 01 : Declare For Referance From Delegate

            // StringFuncDelegate? stringFunc ;

            // // Step02 : Initialize Reference From Delegate [Pointer To Function]

            // stringFunc = new StringFuncDelegate(StringFunctions.GetCountOfUppercaseChar);

            // stringFunc = StringFunctions.GetCountOfUppercaseChar; //Syntax Sugre
            // stringFunc += StringFunctions.GetCountOfLowercaseChar;
            // // Step03 : Use Delegate Referance [Invoke [Call] Method]

            // stringFunc -= StringFunctions.GetCountOfUppercaseChar;
            // // Remove Referance For Function GetCountOfUpperCaseChar From referance of Delegate

            // int? Result = stringFunc?.Invoke("RoUTE");
            // Console.WriteLine(Result);

            //if (stringFunc is not null)

            // {
            //     Result = stringFunc("RouTE");
            // }
            // else
            // {
            //     Result = -1;
            // }


            #endregion

            #region Example 02

            //int[] Number = { 1,3,2,4,5,6,8,7};
            //SortingStrategyFuncyDelegate SortAsending = SortingStrategies.CompareGreater;
            //SortingAlgorithm.BubbleSort(Number , SortAsending);
            ////SortingAlgorithm.BubbleSort(Number , SortingStrategies.CompareGreater);// In Ascending Order 
            ////SortingAlgorithm.BubbleSort(Number, SortingStrategies.CompareLess);// In Ascending Order 
            //Console.WriteLine("After Sorting");
            //foreach (int item in Number)
            //{
            //    Console.Write(item);
            //}

            #endregion

            #region Example02 With Generic
            //string[] Names = ["Omar", "Mohamed", "Salme", "Hoda"];
            //SortingStrategyFuncyDelegate<string> SortString = SortingStrategies.SortStringAsce;
            //SortingAlgorithm<string>.BubbleSort(Names, SortString);

            //foreach (var item in Names)
            //{
            //    Console.Write(item);
            //}



            #endregion

            #region Example03
            //List<int> Numbers = Enumerable.Range(1, 100).ToList();
            //FilterDelegate<int> Filter01 = FiltersOfList.CheckEven;
            //List<int> OddNumber = FilterListes.FindElement(Numbers, Filter01);

            //List<int> EvenNumber = FilterListes.FindElement(Numbers, FiltersOfList.CheckOdd);

            //foreach (int item in OddNumber)
            //{
            //    Console.Write($"{item}");
            //}

            //List<string> list = ["Youssef" , "Ahmed" ,"Hoda" , "Doaa"];
            //List<string> Names01 = FilterListes.FindElement(list, FiltersOfList.CheckLengthOfString);
            //FilterDelegate<string> Filter02 = FiltersOfList.CheckLengthOfString02;
            //List<string> Names02 = FilterListes.FindElement(list , Filter02);
            //foreach (string str in Names02)
            //{
            //    Console.WriteLine(str);
            //}

            #endregion

            #region Built in Delegate



            #endregion
        }
    }
}
