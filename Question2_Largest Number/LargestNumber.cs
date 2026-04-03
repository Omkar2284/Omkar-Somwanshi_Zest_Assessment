// Largest number code (Array)
using System;

namespace ZestAssessment
{
    class ArrayLogic
    {
        static void Main()
        {
            // some sample data to test the function
            int[] dataPoints = { 42, 15, 88, 23, 91, 4, 77 };
            
            // call the method and store the result
            int result = FindMax(dataPoints);
            
            // Displaying the final answer 
            Console.WriteLine("The largest value we found in the array is: " + result);
        }

        static int FindMax(int[] numbers)
        {
            //  If the array is empty, we should just return 0 
            // to avoid any errors later on.
            if (numbers == null || numbers.Length == 0) 
            {
                return 0;
            }

            // I'll start by assuming the first number is the biggest.
            // Then I'll compare it with the rest of the elements.
            int max = numbers[0]; 
            
            // Starting the loop from index 1 since we already have index 0
            for (int i = 1; i < numbers.Length; i++)
            {
                // If the current number is bigger than our current 'max', 
                // then we update 'max' to be that number.
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }

            }

            // Once the loop is done, 'max' will hold the actual largest value
            return max;
            
        }
    }
}