using System;
using System.Runtime.Remoting.Messaging;
using Unit4.CollectionsLib;

namespace Lesson7
{
    internal class ListOfList
    {
        public static Node<Node<string>> SplitDomino(Node<string> list)
        {
            Node<Node<string>> bigList = null, bigListTail = null;

            Node<string> pos = list;

            while (true)
            {
                Node<Node<string>> bigNode = new Node<Node<string>>(null);
                // באמצע רצף של רשימה - תעתיק את האיבר לרשימה הקטנה


                // שובר רצף של רשימה - רשימה חדשה, איבר חדש ברשימה הגדולה
            }
        }

        public static Node<string> CreateNewList(Node<string> list)
        {
            Node<string> newList = null, newTail = null;
            Node<string> pos = list;

            while (pos.GetNext() != null)
            {
                string current = pos.GetValue(); // small
                string next = pos.GetNext().GetValue(); // left

                char currentLast = current[current.Length - 1]; // l
                char nextFirst = next[0]; // l

                // נוסיף איבר חדש לרשימה החדשה שתחזור
                Node<string> newNode = new Node<string>(pos.GetValue());
                if (newList == null) // איבר ראשון
                {
                    newList = newTail = newNode;
                }
                else// לא איבר ראשון
                {
                    newTail.SetNext(newNode);
                    newTail = newNode;
                }

                if (currentLast != nextFirst)
                    break;

                pos = pos.GetNext();
            }

            // גמרתי לבנות תת-רשימה אחת
            return newList;
        }
    }
}
