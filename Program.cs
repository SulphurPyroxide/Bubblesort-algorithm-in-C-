using System.IO.Pipelines;
using System.Runtime.CompilerServices;
/// HOW IT WORKS:
/// Iterates through an array for the amount of items in the array
/// When iterating, checks the item infront of the current index and swaps them if the item next to the current index is smaller
/// then prints the numbers as odd or even
class SortingProgram
{
    static void BubbleSort()
    {
        int[] Arr1 = [3,5,10,1,8,2,4,6,9,7];
        for (int i = 0; i < Arr1.Length; i++)
        {
            for (int c = 0; c < Arr1.Length - 1; c++) 
            {
                if (Arr1[c] > Arr1[c + 1]) ///if current index is bigger than the next Array item, swap em ///e.g 4,3 >>> 3,4
                {
                    int tempLSR = Arr1[c + 1];
                    int tempGRT = Arr1[c];
                    Arr1[c] = tempLSR;
                    Arr1[c + 1] = tempGRT;
                }
            }
        }
        for (int R = 0; R < Arr1.Length; R++)
        {
            if (Arr1[R] % 2 != 0) ///Odd
            {
                Console.WriteLine(Arr1[R].ToString() + " (Odd)");
            }
            else ///Even
            {
                Console.WriteLine(Arr1[R].ToString() + " (Even)");
            } ///Even numbers do not leave remainders when halved
        }
    }
    static void Main(string[] args)
    {
        BubbleSort();
    }
}
