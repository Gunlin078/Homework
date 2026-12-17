using System.Globalization;
using System.Text;

namespace LinkedListApp
{
    public class Node
    {
        public double Value { get; set; }
        public Node Next { get; set; }

        public Node(double value)
        {
            Value = value;
            Next = null;
        }
    }

    public class SinglyLinkedList
    {
        public Node Head { get; private set; }
        public int Count { get; private set; }

        public SinglyLinkedList()
        {
            Head = null;
            Count = 0;
        }

        public void Add(double value)
        {
            Node newNode = new Node(value);
            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                Node current = Head;
                while (current.Next != null)
                    current = current.Next;
                current.Next = newNode;
            }
            Count++;
        }

        public bool Remove(double value)
        {
            if (Head == null) return false;

            if (Head.Value.Equals(value))
            {
                Head = Head.Next;
                Count--;
                return true;
            }

            Node current = Head;
            while (current.Next != null)
            {
                if (current.Next.Value.Equals(value))
                {
                    current.Next = current.Next.Next;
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

            if (index == 0)
            {
                Head = Head.Next;
                Count--;
                return true;
            }

            Node current = Head;
            for (int i = 0; i < index - 1; i++)
                current = current.Next;

            current.Next = current.Next.Next;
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

        // ==================== MERGE SORT ====================

        public void MergeSort()
        {
            Head = MergeSortRecursive(Head);
        }

        private Node MergeSortRecursive(Node head)
        {
            if (head == null || head.Next == null)
                return head;

            Node middle = GetMiddle(head);
            Node nextOfMiddle = middle.Next;
            middle.Next = null;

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
                if (a.Value <= b.Value)
                {
                    tail.Next = a;
                    a = a.Next;
                }
                else
                {
                    tail.Next = b;
                    b = b.Next;
                }
                tail = tail.Next;
            }

            tail.Next = (a != null) ? a : b;

            return dummy.Next;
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
            SinglyLinkedList list = new SinglyLinkedList();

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
                    }
                }
            }

            list.MergeSort();
            list.Print("\nSorted list (Merge Sort)");
        }
    }
}