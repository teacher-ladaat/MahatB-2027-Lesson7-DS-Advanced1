using System;
using Unit4.CollectionsLib;

namespace Lesson7
{
    internal class Program
    {
        #region page 90 - ex1
        public static Node<int> BuildCycleList(int[] arr)
        {
            Node<int> head = null, tail = null;

            // אין איברים - נחזיר רשימה ריקה
            if (arr.Length == 0)
            {
                return null;
            }

            foreach (int item in arr)
            {
                Node<int> n = new Node<int>(item);

                if (head == null)
                {
                    head = tail = n;
                }
                else // לא איבר ראשון
                {
                    // האחרון יצביע לאיבר החדש
                    tail.SetNext(n);
                    // האיבר החדש הוא יהיה האחרון
                    tail = n;
                }
            }

            // הפך את הרשימה למעגלית
            tail.SetNext(head);

            return head;
        }

        public static void PrintCycleList(Node<int> head)
        {
            Node<int> pos = head;

            if (head == null)
                return;

            // איבר אחד נדפיס מחוץ ללולאה

            // 1. למשל איבר אחרון
            /*
            while (pos.GetNext() != head)
            {
                Console.WriteLine(pos);
                pos = pos.GetNext();
            }

            Console.WriteLine(pos);
            */

            // 2. למשל איבר ראשון
            Console.WriteLine(head);
            pos = head.GetNext();

            while (pos != head)
            {
                Console.WriteLine(pos);
                pos = pos.GetNext();
            }
        }
        #endregion

        public static BinNode<int> StartN(BinNode<int> head, int n)
        {
            BinNode<int> newHead = head;

            // נתקדם מספר פעמים קטן באחד מהמיקום
            for (int i = 1; i <= n - 1; i++)
            {
                newHead = newHead.GetRight();
            }
            // newHead = האיבר במיקום שצריך להיות הראש

            BinNode<int> tail = newHead;
            while (tail.GetRight() != null)
            {
                tail = tail.GetRight();
            }
            // tail = אחרון

            BinNode<int> newTail = newHead.GetLeft();
            while (newTail != null)
            {
                BinNode<int> prev = newTail.GetLeft();

                tail.SetRight(newTail);
                newTail.SetLeft(newHead);
                newTail.SetRight(null);

                newTail = prev;
            }

            newHead.SetLeft(null);
            return newHead;
        }

        public static void Main1(string[] args)
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Node<int> lst1 = BuildCycleList(arr);
            PrintCycleList(lst1);
        }
    }
}
