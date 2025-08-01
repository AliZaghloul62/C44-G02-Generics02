using Common;
using System;
using System.Collections;
using System.Collections.Generic;

namespace C44_G02_Generics02
{
    internal class Program
    {
        static void Main()
        {
            #region 1- Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            //try
            //{
            //    int n, q;
            //    while (true)
            //    {
            //        Console.Write("Enter size of array and number of queries separated by ',': ");
            //        string[] input = Console.ReadLine().Trim().Split(",");
            //        if (input.Length == 2 && int.TryParse(input[0], out n) && int.TryParse(input[1], out q) && n > 0 && q > 0)
            //            break;
            //        Console.WriteLine("Please enter two positive integers.");
            //    }

            //    List<int> array = new List<int>();
            //    while (true)
            //    {
            //        Console.Write($"Enter {n} integers separated by ',': ");
            //        string[] numbers = Console.ReadLine().Trim().Split(",");
            //        if (numbers.Length == n && numbers.All(num => int.TryParse(num, out _)))
            //        {
            //            array = numbers.Select(int.Parse).ToList();
            //            break;
            //        }
            //        Console.WriteLine($"Please enter exactly { n} valid integers.");
            //    }

            //    array.Sort();

            //    for (int i = 1; i <= q; i++)
            //    {
            //        int x;
            //        while (true)
            //        {
            //            Console.Write($"Enter Query #{i} (value X): ");
            //            if (int.TryParse(Console.ReadLine().Trim(), out x))
            //                break;
            //            Console.WriteLine("Please enter a valid integer.");
            //        }

            //        int index = Helpers.LeftNumber(array, x);
            //        int count = array.Count - index;
            //        Console.WriteLine($"Count: {count}");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            #endregion

            #region 2- Given a number N and an array of N numbers. Determine if it's palindrome or not.
            //try
            //{
            //    Console.WriteLine("=== Palindrome Array Checker ===");

            //    int n;
            //    while (true)
            //    {
            //        Console.Write("Enter size of array (N): ");
            //        if (int.TryParse(Console.ReadLine()?.Trim(), out n) && n > 0)
            //            break;

            //        Console.WriteLine("Please enter a positive integer.");
            //    }

            //    List<int> array;
            //    while (true)
            //    {
            //        Console.Write($"Enter {n} integers separated by ',' (e.g., 1,2,3): ");
            //        string[] input = Console.ReadLine()?.Trim().Split(",");

            //        if (input.Length == n && input.All(num => int.TryParse(num.Trim(), out _)))
            //        {
            //            array = input.Select(num => int.Parse(num.Trim())).ToList();
            //            break;
            //        }

            //        Console.WriteLine($"Please enter exactly {n} valid integers.");
            //    }

            //    bool isPalindrome = true;
            //    for (int i = 0; i < n / 2; i++)
            //    {
            //        if (array[i] != array[n - 1 - i])
            //        {
            //            isPalindrome = false;
            //            break;
            //        }
            //    }

            //    Console.WriteLine(isPalindrome
            //        ? "The array is a palindrome."
            //        : "The array is not a palindrome.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            #endregion

            #region 3- Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //try
            //{
            //    Queue<int> queue = new Queue<int>();

            //    Console.WriteLine("Enter integers one by one to add to the queue.");

            //    while (true)
            //    {
            //        Console.Write("Enter a number (or 'OK' to finish): ");
            //        string input = Console.ReadLine()?.Trim();

            //        if (string.Equals(input, "ok", StringComparison.OrdinalIgnoreCase))
            //            break;

            //        if (int.TryParse(input, out int number))
            //        {
            //            queue.Enqueue(number);
            //            Console.WriteLine($"Added {number} to the queue.");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Please enter a valid integer.");
            //        }
            //    }
            //    Console.Clear();
            //    Console.WriteLine("Original Queue: " + string.Join(",", queue));

            //    Stack<int> stack = new Stack<int>();
            //    while (queue.Count > 0)
            //    {
            //        stack.Push(queue.Dequeue());
            //    }
            //    while (stack.Count > 0)
            //    {
            //        queue.Enqueue(stack.Pop());
            //    }
            //    Console.WriteLine("Reversed Queue: " + string.Join(",", queue));
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            #endregion

            #region 4- Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //Console.Write("Enter a string of parentheses: ");
            //string parentheses = Console.ReadLine();

            //bool result = Helpers.IsBalanced(parentheses);
            //Console.WriteLine(result ? "Balanced" : "Not Balanced");
            #endregion

            #region 5- Given an array, implement a function to remove duplicate elements from an array.
            //Console.Write("Enter integers separated by ',': ");
            //string[] input = Console.ReadLine()?.Split(",");
            //int[] array;

            //if (input != null && input.All(s => int.TryParse(s.Trim(), out _)))
            //{
            //    array = input.Select(int.Parse).ToArray();

            //    Console.Clear();
            //    Console.WriteLine("Array before removing duplicates:");
            //    Console.WriteLine(string.Join(",", array));

            //    int[] result = Helpers.RemoveDuplicates(array);

            //    Console.WriteLine("Array after removing duplicates:");
            //    Console.WriteLine(string.Join(",", result));
            //}
            //else
            //{
            //    Console.WriteLine("Please enter valid integers.");
            //}
            #endregion

            #region 6- Given an array list , implement a function to remove all odd numbers from it.
            //ArrayList list = new ArrayList();

            //Console.WriteLine("=== Enter integers to fill the ArrayList ===");

            //while (true)
            //{
            //    Console.Write("Enter a number (or 'OK'): ");
            //    string input = Console.ReadLine()?.Trim();

            //    if (string.Equals(input, "ok", StringComparison.OrdinalIgnoreCase))
            //        break;

            //    if (int.TryParse(input, out int number))
            //    {
            //        list.Add(number);
            //    }
            //    else
            //    {
            //        Console.WriteLine("Please enter a valid integer.");
            //    }
            //}
            //Console.Clear();
            //Console.WriteLine($"Original ArrayList: {string.Join(",", list.ToArray())}");

            //Helpers.RemoveOddNumbers(list);

            //Console.WriteLine($"After Removing Odd Numbers: {string.Join(",", list.ToArray())}");
            #endregion

            #region 7- Implement a queue that can hold different data types. 
            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(111);         // int
            //queue.Enqueue("Ali");   // string
            //queue.Enqueue(3.14);      // double

            //Console.WriteLine("Queue contents:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine($"{item} (Type: {item.GetType().Name})");
            //}
            #endregion

            #region 8- Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            //Stack<int> stack = new Stack<int>();

            //Console.WriteLine("Enter integers to push onto the stack. Type 'done' to finish.");

            //while (true)
            //{
            //    Console.Write("Enter a number (or 'Ok'): ");
            //    string input = Console.ReadLine()?.Trim();

            //    if (input.Equals("ok", StringComparison.OrdinalIgnoreCase))
            //        break;

            //    if (int.TryParse(input, out int number))
            //    {
            //        stack.Push(number);
            //    }
            //    else
            //    {
            //        Console.WriteLine("Please enter a valid integer.");
            //    }
            //}

            //int target;
            //while (true)
            //{
            //    Console.Write("\nEnter the target integer to search for: ");
            //    string input = Console.ReadLine()?.Trim();

            //    if (int.TryParse(input, out target))
            //        break;

            //    Console.WriteLine("Please enter a valid integer.");
            //}

            //Helpers.SearchInStack(stack, target);
            #endregion

            #region 9- Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //int[] arr1 = { 1, 2, 3, 4, 4, 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4, 1, 2, 3, 4, 4 };

            //List<int> intersection = Helpers.GetIntersection(arr1, arr2, out Dictionary<int, int> counts);

            //Console.WriteLine("Intersection: [" + string.Join(", ", intersection) + "]");

            //Console.WriteLine("\nCounts:");
            //foreach (var pair in counts)
            //{
            //    Console.WriteLine($"{pair.Key} appears {pair.Value} times in each array.");
            //}
            #endregion

            #region 10- Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            //ArrayList list = new ArrayList { 10, 20, 30, 80, 90 };
            //int target = 110;

            //List<int> result = Helpers.FindSublistWithSum(list, target);

            //if (result.Count > 0)
            //{
            //    Console.WriteLine("Sublist that sums to " + target + ":");
            //    Console.WriteLine("[" + string.Join(",", result) + "]");
            //}
            //else
            //{
            //    Console.WriteLine("No sublist found that sums to " + target);
            //}
            #endregion

            #region 11- Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order.
            //Queue<int> queue = new Queue<int>(new[] { 12,5,8,5,8,6,1,2,0});
            //int k = 5;

            //Console.WriteLine("Original Queue: " + string.Join(",", queue));
            //Helpers.ReverseFirstK(queue, k);
            //Console.WriteLine("After reversing first " + k + " elements: " + string.Join(",", queue));
            #endregion
        }

    }
}