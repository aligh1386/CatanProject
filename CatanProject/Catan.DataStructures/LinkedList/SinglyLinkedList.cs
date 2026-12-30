
using System;
using System.Collections.Generic;

namespace Catan.DataStructures.LinkedList
{
    public class SinglyLinkedList<T>
    {
        private class Node
        {
            public T Data;
            public Node? Next;

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node? head;
        private Node? tail;

        public int Count { get; private set; }

        // اضافه کردن در انتهای لیست
        public void Append(T data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail!.Next = newNode;
                tail = newNode;
            }

            Count++;
        }

        // درج در موقعیت مشخص
        public void InsertAt(int index, T data)
        {
            if (index < 0 || index > Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            Node newNode = new Node(data);

            if (index == 0)
            {
                newNode.Next = head;
                head = newNode;

                if (tail == null)
                    tail = newNode;
            }
            else if (index == Count)
            {
                tail!.Next = newNode;
                tail = newNode;
            }
            else
            {
                Node current = head!;

                for (int i = 0; i < index - 1; i++)
                {
                    current = current.Next!;
                }

                newNode.Next = current.Next;
                current.Next = newNode;
            }

            Count++;
        }

        // حذف از موقعیت مشخص
        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                return false;

            if (index == 0)
            {
                head = head!.Next;

                if (head == null)
                    tail = null;
            }
            else
            {
                Node current = head!;

                for (int i = 0; i < index - 1; i++)
                {
                    current = current.Next!;
                }

                Node nodeToRemove = current.Next!;

                current.Next = nodeToRemove.Next;

                if (nodeToRemove == tail)
                    tail = current;
            }

            Count--;

            return true;
        }

        // جست‌وجوی یک مقدار
        public bool Contains(T data)
        {
            Node? current = head;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(
                    current.Data, data))
                {
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        // پیمایش تمام عناصر
        public void Traverse(Action<T> action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            Node? current = head;

            while (current != null)
            {
                action(current.Data);

                current = current.Next;
            }
        }

        // دریافت عنصر در موقعیت مشخص
        public T GetAt(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            Node current = head!;

            for (int i = 0; i < index; i++)
            {
                current = current.Next!;
            }

            return current.Data;
        }

        // خالی کردن لیست
        public void Clear()
        {
            head = null;
            tail = null;
            Count = 0;
        }
    }
}
