
using System;
using System.Collections.Generic;
using Catan.DataStructures.LinkedList;

namespace Catan.DataStructures.HashMap
{
    public class HashMap<TKey, TValue> where TKey : notnull
    {
        private class Entry
        {
            public TKey Key;
            public TValue Value;

            public Entry(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }
        }

        private SinglyLinkedList<Entry>[] buckets;

        public int Count { get; private set; }

        public int Capacity
        {
            get { return buckets.Length; }
        }

        public double LoadFactor
        {
            get { return (double)Count / Capacity; }
        }

        // سازنده کلاس
        public HashMap(int initialCapacity = 8)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            buckets = new SinglyLinkedList<Entry>[initialCapacity];

            for (int i = 0; i < buckets.Length; i++)
            {
                buckets[i] = new SinglyLinkedList<Entry>();
            }

            Count = 0;
        }

        // تبدیل کی به اندکس ارایه
        // این تابع کلید را به یک شماره خانه در آرایه تبدیل می‌کند. با این کار همیشه اندیس معتبر و غیرمنفی خواهیم داشت.
        private int GetIndex(TKey key)
        {
            int hash = key.GetHashCode() & 0x7fffffff;

            return hash % buckets.Length;
        }

        // ااضافه کردن یا اپدیدت کی
        // اگر کلید از قبل وجود داشته باشد، مقدار قبلی را به‌روزرسانی می‌کند
        public void Put(TKey key, TValue value)
        {
            int index = GetIndex(key);

            int foundIndex = -1;

            buckets[index].Traverse(entry =>
            {
                if (EqualityComparer<TKey>.Default.Equals(entry.Key, key))
                {
                    foundIndex = 0;
                    entry.Value = value;
                }
            });

            if (foundIndex == 0)
                return;

            if ((double)(Count + 1) / Capacity > 0.75)
            {
                Resize(Capacity * 2);
                index = GetIndex(key);
            }

            buckets[index].Append(new Entry(key, value));

            Count++;
        }

        // گرفتن ارزش ان کی
        public TValue Get(TKey key)
        {
            int index = GetIndex(key);

            TValue result = default!;
            bool found = false;

            buckets[index].Traverse(entry =>
            {
                if (EqualityComparer<TKey>.Default.Equals(entry.Key, key))
                {
                    result = entry.Value;
                    found = true;
                }
            });

            if (!found)
                throw new KeyNotFoundException("Key was not found.");

            return result;
        }

        // برسی وضعیت کی  که وجود داره
        public bool Contains(TKey key)
        {
            int index = GetIndex(key);

            bool found = false;

            buckets[index].Traverse(entry =>
            {
                if (EqualityComparer<TKey>.Default.Equals(entry.Key, key))
                {
                    found = true;
                }
            });

            return found;
        }

        // حذف کی و ارزش ان
        public bool Remove(TKey key)
        {
            int index = GetIndex(key);

            int position = 0;
            int foundPosition = -1;

            buckets[index].Traverse(entry =>
            {
                if (EqualityComparer<TKey>.Default.Equals(entry.Key, key))
                {
                    foundPosition = position;
                }

                position++;
            });

            if (foundPosition == -1)
                return false;

            buckets[index].RemoveAt(foundPosition);

            Count--;

            return true;
        }

        // تغییر سایز و ری هش کردن 
        public void Resize(int newCapacity)
        {
            if (newCapacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            SinglyLinkedList<Entry>[] oldBuckets = buckets;

            buckets = new SinglyLinkedList<Entry>[newCapacity];

            for (int i = 0; i < buckets.Length; i++)
            {
                buckets[i] = new SinglyLinkedList<Entry>();
            }

            int oldCount = Count;
            Count = 0;

            foreach (SinglyLinkedList<Entry> bucket in oldBuckets)
            {
                bucket.Traverse(entry =>
                {
                    int index = GetIndex(entry.Key);

                    buckets[index].Append(
                        new Entry(entry.Key, entry.Value)
                    );

                    Count++;
                });
            }

            if (Count != oldCount)
                throw new InvalidOperationException("Rehash failed.");
        }
    }
}
