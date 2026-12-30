
using System;
using System.Collections.Generic;

namespace Catan.DataStructures.Heaps
{
    public class MinHeap<T>
    {
        private T[] items;
        private readonly IComparer<T> comparer;

        public int Count { get; private set; }

        public bool IsEmpty
        {
            get { return Count == 0; }
        }

        // سازنده تابع
        public MinHeap(int initialCapacity = 8)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            items = new T[initialCapacity];
            comparer = Comparer<T>.Default;
            Count = 0;
        }

        // اضافه کردن ایتم جدید
        public void Insert(T item)
        {
            if (Count == items.Length)
                Resize(items.Length * 2);

            items[Count] = item;

            SiftUp(Count);

            Count++;
        }

        // برگشت کوچک ترین ایتم بدون ریمو شدن
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Heap is empty.");

            return items[0];
        }

        // حذف و برگشت کوچک ترین ایتم
        public T ExtractMin()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Heap is empty.");

            T min = items[0];

            Count--;

            if (Count > 0)
            {
                items[0] = items[Count];
                SiftDown(0);
            }

            items[Count] = default!;

            return min;
        }

        // به سمت بالا شیفت دادن
        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                if (comparer.Compare(items[index], items[parent]) >= 0)
                    break;

                Swap(index, parent);

                index = parent;
            }
        }

        // به سمت پایین شیفت دادن
        private void SiftDown(int index)
        {
            while (true)
            {
                int left = (index * 2) + 1;
                int right = (index * 2) + 2;

                int smallest = index;

                if (left < Count &&
                    comparer.Compare(items[left], items[smallest]) < 0)
                {
                    smallest = left;
                }

                if (right < Count &&
                    comparer.Compare(items[right], items[smallest]) < 0)
                {
                    smallest = right;
                }

                if (smallest == index)
                    break;

                Swap(index, smallest);

                index = smallest;
            }
        }

        // جابجایی 2 المنت
        private void Swap(int first, int second)
        {
            T temp = items[first];

            items[first] = items[second];
            items[second] = temp;
        }

        // افزایش فضا ارایه
        private void Resize(int newCapacity)
        {
            T[] newItems = new T[newCapacity];

            Array.Copy(items, newItems, Count);

            items = newItems;
        }

        // پاکسازی
        public void Clear()
        {
            Array.Clear(items, 0, items.Length);
            Count = 0;
        }
    }
}
