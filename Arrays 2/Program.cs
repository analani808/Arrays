using System;

class Program
{
    static void Main()
    {
        // 1. Create and initialize the integer array
        int[] array = { 3, 5, -4, 8, 11, 1, -1, 6 };

        // 2. Read targetSum from the console
        Console.Write("Enter targetSum: ");
        int targetSum = int.Parse(Console.ReadLine());

        // 3. Count how many pairs match targetSum to determine the result array size
        int pairCount = 0;
        for (int i = 0; i < array.Length; i++)
        {
            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[i] + array[j] == targetSum)
                {
                    pairCount++;
                }
            }
        }

        // 4. Create a jagged array (array of pairs) and fill it with matching pairs
        int[][] resultArray = new int[pairCount][];
        int index = 0;

        for (int i = 0; i < array.Length; i++)
        {
            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[i] + array[j] == targetSum)
                {
                    resultArray[index] = new int[] { array[i], array[j] };
                    index++;
                }
            }
        }

        // 5. Print the resulting array of pairs in the required format
        Console.Write("resultArray = [ ");
        for (int i = 0; i < resultArray.Length; i++)
        {
            Console.Write($"[{resultArray[i][0]}, {resultArray[i][1]}]");
            if (i < resultArray.Length - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine(" ]");
    }
}
