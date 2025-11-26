using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;

namespace Advanced_Csharp
{
    /*
        int[] Arr_1_Diementional = new int[1];                       1D
        int[,] Arr_2_Diementional = new int[1,1];                    2D
        int[,,,] Arr_4_Diementional = new int[1, 1, 1, 1 ];          4D   
     */

    public class Arrays
    {

        int[,] Arr1 = new int[2, 3]
        {
           { 1,2,3},
           { 4,5,6}
            
        };
        int[,,] Arr2 = new int[2, 3, 2]
        {
            {{1,2 },{3,4},{5,6 } },{{7,8 },{9,10 },{11,12 } }
        };


      

         static void CreateInstanceMethod()
        {

             //  create array with createinstance method (dynamic allocation at runtime)
            int[] _1dDynamicArray = (int[])Array.CreateInstance(typeof(int), 5); // 1D array with 5 row

            int[,] _2dDynamicArray = (int[,])Array.CreateInstance(typeof(int), 5, 2); // 2D array with 5 row and 2 columns

            Console.WriteLine("Create Instance Method");
            int[] _1dArrayToAdd = new int[] { 1, 2, 3, 4, 5, };

          _1dDynamicArray = _1dDynamicArray.Concat(_1dArrayToAdd).ToArray();  
           
            Console.WriteLine("items added to 1d array");
            Console.WriteLine("1D elements");
            foreach(var e in _1dDynamicArray)
            {
                Console.Write(e + " "); 
            }
            Console.WriteLine();

        }
        static void MultipleTypeArray()
        {
            // create array with multiple type

            (int, string)[] multiTypeArray = new (int, string)[] { (1,"Abdullah"),(2,"Zeynep")};

            Console.WriteLine("multiple type array results are ");
            foreach(var e in multiTypeArray)
            {
                Console.WriteLine("ID: "+ e.Item1+" " + "Name: "+ e.Item2);
            }
        }
        public static void ArraysDemo()
        {
            CreateInstanceMethod();
            MultipleTypeArray();

        }
    }

}
