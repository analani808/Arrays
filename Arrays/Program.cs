using System;

class Program
{
    static void Main()
    {
        // 1. Create and initialize two one-dimensional arrays
        int[] firstArray = { 1, 2, 3 };
        int[] secondArray = { 4, 5, 6 };

        // 2. Create a new array with a size equal to the sum of both arrays
        int[] resultArray = new int[firstArray.Length + secondArray.Length];

        // 3. Copy elements from the first array into the result array
        for (int i = 0; i < firstArray.Length; i++)
        {
            resultArray[i] = firstArray[i];
        }

        // 4. Copy elements from the second array into the result array
        for (int i = 0; i < secondArray.Length; i++)
        {
            resultArray[firstArray.Length + i] = secondArray[i];
        }

        // 5. Print the merged array
        Console.WriteLine("resultArray = [" + string.Join(", ", resultArray) + "]");
    }
}
