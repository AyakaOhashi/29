using System;
using System.Collections.Generic;

namespace GenericDemo
{
    public class SimpleStack<T>
    {
        private List<T> items = new List<T>();

        public int Count
        {
            get { return items.Count; }
        }

        public void Push(T item)
        {
            items.Add(item);
        }

        public T Pop()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Stack is empty.");
                return default(T);
            }

            T item = items[items.Count - 1];

            items.RemoveAt(items.Count - 1);

            return item;
        }

        public T Peek()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Stack is empty.");
                return default(T);
            }

            return items[items.Count - 1];
        }
    }
}