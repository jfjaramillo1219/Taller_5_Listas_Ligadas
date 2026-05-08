// File: DoublyLinkedList.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace Taller_5_Listas_Ligadas
{
    // Generic Doubly Linked List with automated ascending insertion logic
    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        private DoubleNode<T>? Head;
        private DoubleNode<T>? Tail;

        public DoublyLinkedList()
        {
            Head = null;
            Tail = null;
        }

        // 1. ADD: Logic for native ascending insertion
        public void Add(T data)
        {
            DoubleNode<T> newNode = new DoubleNode<T>(data);

            if (Head == null)
            {
                Head = Tail = newNode;
                return;
            }

            // Case: Insert at the beginning
            if (data.CompareTo(Head.Data) <= 0)
            {
                newNode.Next = Head;
                Head.Previous = newNode;
                Head = newNode;
                return;
            }

            // Case: Insert at the end
            if (data.CompareTo(Tail!.Data) >= 0)
            {
                newNode.Previous = Tail;
                Tail.Next = newNode;
                Tail = newNode;
                return;
            }

            // Case: Insert in the correct sorted position
            DoubleNode<T>? current = Head;
            while (current != null && current.Data.CompareTo(data) < 0)
            {
                current = current.Next;
            }

            newNode.Next = current;
            newNode.Previous = current!.Previous;
            current.Previous!.Next = newNode;
            current.Previous = newNode;
        }

        // 2. SHOW FORWARD: Traverses from Head to Tail
        public void ShowForward()
        {
            if (Head == null) { Console.WriteLine("La lista esta vacia."); return; }
            DoubleNode<T>? current = Head;
            while (current != null)
            {
                Console.Write($"{current.Data} ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        // 3. SHOW BACKWARD: Traverses from Tail to Head
        public void ShowBackward()
        {
            if (Tail == null) { Console.WriteLine("La lista esta vacia."); return; }
            DoubleNode<T>? current = Tail;
            while (current != null)
            {
                Console.Write($"{current.Data} ");
                current = current.Previous;
            }
            Console.WriteLine();
        }

        // 4. SORT DESCENDING: Physically swaps pointers to reverse the list
        public void SortDescending()
        {
            if (Head == null || Head.Next == null) return;

            DoubleNode<T>? current = Head;
            DoubleNode<T>? temp = null;

            while (current != null)
            {
                temp = current.Previous;
                current.Previous = current.Next;
                current.Next = temp;
                current = current.Previous;
            }

            if (temp != null)
            {
                Tail = Head;
                Head = temp.Previous;
            }
        }

        // 5. SHOW MODES: Calculates frequencies to find the mode(s)
        public void ShowModes()
        {
            var frequencies = GetFrequencies();
            if (frequencies.Count == 0) return;

            int maxFrequency = frequencies.Values.Max();
            var modes = frequencies.Where(f => f.Value == maxFrequency).Select(f => f.Key);

            Console.WriteLine($"Moda(s): {string.Join(", ", modes)} (Frecuencia: {maxFrequency})");
        }

        // 6. SHOW GRAPH: Displays an occurrence histogram with asterisks
        public void ShowGraph()
        {
            var frequencies = GetFrequencies();
            foreach (var entry in frequencies)
            {
                Console.WriteLine($"{entry.Key} {new string('*', entry.Value)}");
            }
        }

        // 7. EXISTS: Returns true if the element is in the list
        public bool Exists(T data)
        {
            DoubleNode<T>? current = Head;
            while (current != null)
            {
                if (current.Data.CompareTo(data) == 0) return true;
                current = current.Next;
            }
            return false;
        }

        // 8. DELETE ONE: Removes the first match
        public bool DeleteOne(T data)
        {
            DoubleNode<T>? current = Head;
            while (current != null)
            {
                if (current.Data.CompareTo(data) == 0)
                {
                    UnlinkNode(current);
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        // 9. DELETE ALL: Removes every match found
        public void DeleteAll(T data)
        {
            DoubleNode<T>? current = Head;
            while (current != null)
            {
                DoubleNode<T>? nextNode = current.Next;
                if (current.Data.CompareTo(data) == 0) UnlinkNode(current);
                current = nextNode;
            }
        }

        // Private helper method for frequency counting
        private Dictionary<T, int> GetFrequencies()
        {
            var counts = new Dictionary<T, int>();
            DoubleNode<T>? current = Head;
            while (current != null)
            {
                if (counts.ContainsKey(current.Data)) counts[current.Data]++;
                else counts[current.Data] = 1;
                current = current.Next;
            }
            return counts;
        }

        // Logic to update pointers and remove a node from the chain
        private void UnlinkNode(DoubleNode<T> node)
        {
            if (node.Previous != null) node.Previous.Next = node.Next;
            else Head = node.Next;

            if (node.Next != null) node.Next.Previous = node.Previous;
            else Tail = node.Previous;
        }
    }
}