using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public static class Helpers
    {
        #region 1- Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
        public static int LeftNumber(List<int> arr, int x)
        {
            int left = 0, right = arr.Count;

            while (left < right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] <= x)
                    left = mid + 1;
                else
                    right = mid;
            }

            return left;
        }
        #endregion

        #region 4- Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
        public static bool IsBalanced(string parentheses)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in parentheses)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (stack.Count == 0) 
                        return false;

                    char top = stack.Pop();
                    if (!IsPairOfParenthesesAreMatching(top, ch))
                        return false;
                }
            }

            return stack.Count == 0;
        }

        public static bool IsPairOfParenthesesAreMatching(char open, char close)
        {
            //return true if the open and close parentheses are matching pairs
            return (open == '(' && close == ')') ||
                   (open == '{' && close == '}') ||
                   (open == '[' && close == ']');
        }
        #endregion

        #region 5- Given an array, implement a function to remove duplicate elements from an array.
        public static int[] RemoveDuplicates(int[] arr)
        {
            HashSet<int> uniqueArray = new HashSet<int>(arr);
            return uniqueArray.ToArray();
        }
        #endregion

        #region 6- Given an array list , implement a function to remove all odd numbers from it.
        public static void RemoveOddNumbers(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] is int num && num % 2 != 0)
                {
                    list.RemoveAt(i);
                }
            }
        }
        #endregion

        #region 8- Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).
        public static void SearchInStack(Stack<int> stack, int target)
        {
            int count = 0;
            bool found = false;

            foreach (int item in stack)
            {
                count++;
                if (item == target)
                {
                    found = true;
                    break;
                }
            }

            if (found)
                Console.WriteLine($"Target was found successfully and the count = {count-1}");
            else
                Console.WriteLine("Target was not found.");
        }
        #endregion

        #region 9- Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
        public static List<int> GetIntersection(int[] arr1, int[] arr2, out Dictionary<int, int> intersectionCounts)
        {
            Dictionary<int, int> freq = new Dictionary<int, int>();
            foreach (int num in arr1)
            {
                if (freq.ContainsKey(num))
                    freq[num]++;
                else
                    freq[num] = 1;
            }

            List<int> result = new List<int>();
            intersectionCounts = new Dictionary<int, int>();

            foreach (int num in arr2)
            {
                if (freq.ContainsKey(num) && freq[num] > 0)
                {
                    result.Add(num);
                    freq[num]--;

                    if (intersectionCounts.ContainsKey(num))
                        intersectionCounts[num]++;
                    else
                        intersectionCounts[num] = 1;
                }
            }

            return result;
        }
        #endregion

        #region 10- Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
        public static List<int> FindSublistWithSum(ArrayList list, int target)
        {
            int start = 0, currentSum = 0;
            List<int> result = new List<int>();

            for (int end = 0; end < list.Count; end++)
            {
                int value = (int)list[end];
                currentSum += value;

                while (currentSum > target && start <= end)
                {
                    currentSum -= (int)list[start];
                    start++;
                }

                if (currentSum == target)
                {
                    result.Clear();
                    for (int i = start; i <= end; i++)
                        result.Add((int)list[i]);
                    break;
                }
            }

            return result;
        }
        #endregion

        #region 11- Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order.
        public static void ReverseFirstK(Queue<int> queue, int k)
        {
            if (k <= 0 || k > queue.Count)
            {
                Console.WriteLine("Invalid value for k.");
                return;
            }

            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            int size = queue.Count;
            for (int i = 0; i < size - k; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }
        #endregion
    }
}
