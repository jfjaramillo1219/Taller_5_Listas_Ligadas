// File: DoubleNode.cs
// This class represents a single node in the doubly linked list structure.
namespace Taller_5_Listas_Ligadas
{
    public class DoubleNode<T>
    {
        // Data stored in the node
        public T Data { get; set; }

        // Pointer to the next node
        public DoubleNode<T>? Next { get; set; }

        // Pointer to the previous node
        public DoubleNode<T>? Previous { get; set; }

        // Constructor to initialize the node with data
        public DoubleNode(T data)
        {
            Data = data;
            Next = null;
            Previous = null;
        }
    }
}