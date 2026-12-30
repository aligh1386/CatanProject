
using System;

namespace Catan.DataStructures.Queue
{
    public class CircularQueue<T>
    {
        // معریف متغیر ها
        private T[] items;

        private int front;
        private int count;

        public int Count
        {
            get { return count; }
        }

        public int Capacity
        {
            get { return items.Length; }
        }

        public bool IsEmpty
        {
            get { return count == 0; }
        }

        // سازنده کلاس
        public CircularQueue(int initialCapacity = 8)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            items = new T[initialCapacity];

            front = 0;
            count = 0;
        }

        // اضافه کردن ایتم در اخر ارایه
        public void Enqueue(T item)
        {
            if (count == items.Length)
            {
                Resize(items.Length * 2);
            }

            // این خط باعث میشه این صف حلقوی بشه    
            int index = (front + count) % items.Length;

            items[index] = item;

            count++;
        }

        // حذف اولین ایتم
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty.");

            T item = items[front];

            items[front] = default!;

            front = (front + 1) % items.Length;

            count--;

            if (count == 0)
                front = 0;

            return item;
        }

        // برگشت اولین ایتم بدون حذف ان
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty.");

            return items[front];
        }

        // افزایش فضا ارایه
        private void Resize(int newCapacity)
        {
            T[] newItems = new T[newCapacity];

            for (int i = 0; i < count; i++)
            {
                int oldIndex = (front + i) % items.Length;

                newItems[i] = items[oldIndex];
            }

            items = newItems;

            front = 0;
        }

        // حذف تمام ایتم ها
        public void Clear()
        {
            Array.Clear(items, 0, items.Length);

            front = 0;
            count = 0;
        }
    }
}
