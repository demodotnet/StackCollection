using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackCollection
{
    /*
     * Generic Collection:
     * Stack is a Generic Collection that follows the last in first out principle.
     * perfect for scenarios where the most recent item needs to
     * be accessed first.
     * 
     * Operations in Stack<T>:
     * Push(T item):Adds an item to the top 
     * Pop():Removes and returns the top item.
     * Peek():Returns the top item without removing it.
     * Count():Gets the number of elements.
     * Clear():Removes all elements.
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("ABC");
            stack.Push("Welcome");
            stack.Push("C#");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Top item is "+stack.Peek());
            Console.WriteLine("Removed is "+stack.Pop());
            Console.WriteLine("After pop elements are");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            string[] arr = new string[3];
            stack.CopyTo(arr, 1);
            Console.WriteLine("After copying elements to array arr");
            foreach(var item in arr)
            {
                Console.WriteLine(item);
            }
            stack.Clear();
            Console.WriteLine("number of elements are "+stack.Count()); 

        }
    }
}
