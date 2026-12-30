
using System;

namespace Catan.DataStructures.Stack
{
    public class Stack<T>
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

        private Node? top;

        public int Count { get; private set; }

        public bool IsEmpty
        {
            get
            {
                return Count == 0;
            }
        }

        // اضافه کردن عنصر به بالای پشته
        public void Push(T data)
        {
            Node newNode = new Node(data);

            newNode.Next = top;

            top = newNode;

            Count++;
        }

        // برداشتن عنصر بالای پشته
        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException(
                    "Stack is empty.");

            T data = top!.Data;

            top = top.Next;

            Count--;

            return data;
        }

        // مشاهده عنصر بالای پشته بدون حذف آن
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException(
                    "Stack is empty.");

            return top!.Data;
        }

        // خالی کردن پشته
        public void Clear()
        {
            top = null;

            Count = 0;
        }
    }
}
