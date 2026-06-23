using GenericDemo;

namespace App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SimpleStack<string> stack = new SimpleStack<string>();

            stack.Push("Potion");
            stack.Push("Sword");
            stack.Push("Shield");

            Console.WriteLine("Count: " + stack.Count);

            Console.WriteLine("Peek: " + stack.Peek());

            Console.WriteLine("Pop: " + stack.Pop());

            Console.WriteLine("Count: " + stack.Count);

            Console.WriteLine("Peek: " + stack.Peek());
        }
    }
}