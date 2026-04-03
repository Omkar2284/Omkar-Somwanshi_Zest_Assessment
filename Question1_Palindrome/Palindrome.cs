// Palindrome code 
using System;

namespace ZestAssessment  
{
    class Program  
    {
         static void Main()
         {
            Console.Write("Enter a string to check if it's a palindrome: ");
            string input = Console.ReadLine();

             // Calling our custom function to handle the logic
            if (IsPalindrome(input))   
            {
                 Console.WriteLine("Result: It is a palindrome."); 
            }
            
            else
            {
                 Console.WriteLine("Result: Not a palindrome.");
            }
         }

         static bool IsPalindrome(string text)
         {
             // First, check if the user actually typed something
            if (string.IsNullOrWhiteSpace(text)) return false;

            // Remove spaces and convert to lowercase for an accurate check
            string cleaned = text.Replace(" ", "").ToLower();

            // Using two pointers (left and right) to compare characters from both ends
            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                //If characters do not match, we can exit early
                if (cleaned[left] != cleaned[right])
                {
                    return false; // Mismatch found 
                }
                
                left++;
                right--;
            }
            return true; // it's a match
         }
    }
}