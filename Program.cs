using System.Globalization;
using System.Text;

namespace LinkedListApp
{
    public class Node
    {
        public double Value { get; set; }
        public Node Next { get; set; }
        public Node Prev { get; set; }

        public Node(double value)
        {
            Value = value;
            Next = null;
            Prev = null;
        }
    }

    public class DoublyLinkedList
    {
        public Node Head { get; private set; }
        public Node Tail { get; private set; }
        public int Count { get; private set; }

        public DoublyLinkedList()
        {
            Head = null;
            Tail = null;
            Count = 0;
        }

        public void Add(double value)
        {
            Node newNode = new Node(value);
            if (Head == null)
            {
                Head = newNode;
                Tail = newNode;
            }
            else
            {
                Tail.Next = newNode;
                newNode.Prev = Tail;
                Tail = newNode;
            }
            Count++;
        }

        public bool Remove(double value)
        {
            Node current = Head;
            while (current != null)
            {
                if (current.Value.Equals(value))
                {
                    if (current.Prev != null)
                        current.Prev.Next = current.Next;
                    else
                        Head = current.Next;

                    if (current.Next != null)
                        current.Next.Prev = current.Prev;
                    else
                        Tail = current.Prev;

                    Count--;
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= Count) return false;

            Node current = Head;
            for (int i = 0; i < index; i++)
                current = current.Next;

            if (current.Prev != null)
                current.Prev.Next = current.Next;
            else
                Head = current.Next;

            if (current.Next != null)
                current.Next.Prev = current.Prev;
            else
                Tail = current.Prev;

            Count--;
            return true;
        }

        public void Print(string title = "List")
        {
            Console.Write($"{title}: ");
            Node current = Head;
            if (current == null)
            {
                Console.WriteLine("(empty)");
                return;
            }
            while (current != null)
            {
                Console.Write($"{current.Value:F2}");
                if (current.Next != null) Console.Write(" -> ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        // Печать списка справа налево (проверка ссылок Prev)
        public void PrintReverse(string title = "Reverse list")
        {
            Console.Write($"{title}: ");
            Node current = Tail;
            if (current == null)
            {
                Console.WriteLine("(empty)");
                return;
            }
            while (current != null)
            {
                Console.Write($"{current.Value:F2}");
                if (current.Prev != null) Console.Write(" <- ");
                current = current.Prev;
            }
            Console.WriteLine();
        }

        // ==================== MERGE SORT ====================

        public void MergeSort()
        {
            Head = MergeSortRecursive(Head);

            if (Head == null)
            {
                Tail = null;
                return;
            }

            Head.Prev = null;

            Node current = Head;
            while (current.Next != null)
                current = current.Next;
            Tail = current;
        }

        private Node MergeSortRecursive(Node head)
        {
            if (head == null || head.Next == null)
                return head;

            Node middle = GetMiddle(head);
            Node nextOfMiddle = middle.Next;

            middle.Next = null;
            if (nextOfMiddle != null)
                nextOfMiddle.Prev = null;

            Node left = MergeSortRecursive(head);
            Node right = MergeSortRecursive(nextOfMiddle);

            return Merge(left, right);
        }

        private Node GetMiddle(Node head)
        {
            if (head == null) return null;

            Node slow = head;
            Node fast = head.Next;

            while (fast != null)
            {
                fast = fast.Next;
                if (fast != null)
                {
                    slow = slow.Next;
                    fast = fast.Next;
                }
            }
            return slow;
        }

        private Node Merge(Node a, Node b)
        {
            Node dummy = new Node(0);
            Node tail = dummy;

            while (a != null && b != null)
            {
                Node chosen;
                if (a.Value <= b.Value)
                {
                    chosen = a;
                    a = a.Next;
                }
                else
                {
                    chosen = b;
                    b = b.Next;
                }

                chosen.Prev = tail;
                tail.Next = chosen;
                tail = chosen;
            }

            Node remaining = (a != null) ? a : b;
            tail.Next = remaining;
            if (remaining != null)
                remaining.Prev = tail;

            Node result = dummy.Next;
            if (result != null)
                result.Prev = null;

            return result;
        }
    }

    class Program
    {
        static bool TryParseToken(string token, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(token)) return false;

            token = token.Replace(',', '.');

            if (token.Contains('/'))
            {
                string[] parts = token.Split('/');
                if (parts.Length == 2 &&
                    double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double num) &&
                    double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double den) &&
                    den != 0)
                {
                    value = num / den;
                    if (value == 0) value = 0;
                    return true;
                }
                return false;
            }

            bool ok = double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
            if (ok && value == 0) value = 0;
            return ok;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            DoublyLinkedList list = new DoublyLinkedList();

            Console.WriteLine("Enter real numbers separated by spaces:");
            Console.Write("> ");
            string line = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(line))
            {
                foreach (string token in line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (TryParseToken(token, out double value))
                        list.Add(value);
                }
            }

            Console.WriteLine($"\nNumber of elements entered: {list.Count}");
            list.Print("Original list");
            list.PrintReverse("Original list (reverse)");

            if (list.Count > 0)
            {
                Console.Write("\nEnter a value to remove (or leave empty to skip): ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    if (TryParseToken(input.Trim(), out double toRemove))
                    {
                        bool removed = list.Remove(toRemove);
                        Console.WriteLine(removed
                            ? $"Value {toRemove} removed."
                            : $"Value {toRemove} not found.");
                        list.Print("List after removal");
                        list.PrintReverse("List after removal (reverse)");
                    }
                }
            }

            list.MergeSort();
            list.Print("\nSorted list (Merge Sort)");
            list.PrintReverse("Sorted list (reverse)");
        }
    }
}