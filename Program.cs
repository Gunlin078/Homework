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

    public class CircularDoublyLinkedList
    {
        public Node Head { get; private set; }
        public Node Tail { get; private set; }
        public int Count { get; private set; }

        public CircularDoublyLinkedList()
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
                newNode.Next = newNode;
                newNode.Prev = newNode;
            }
            else
            {
                newNode.Next = Head;      // новый узел -> начало
                newNode.Prev = Tail;      // новый узел <- конец
                Tail.Next = newNode;      // старый конец -> новый
                Head.Prev = newNode;      // начало <- новый
                Tail = newNode;
            }
            Count++;
        }

        public bool Remove(double value)
        {
            if (Head == null) return false;

            Node current = Head;
            do
            {
                if (current.Value.Equals(value))
                {
                    RemoveNode(current);
                    return true;
                }
                current = current.Next;
            } while (current != Head);

            return false;
        }

        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= Count) return false;

            Node current = Head;
            for (int i = 0; i < index; i++)
                current = current.Next;

            RemoveNode(current);
            return true;
        }

        private void RemoveNode(Node node)
        {
            if (Count == 1)
            {
                Head = null;
                Tail = null;
            }
            else
            {
                node.Prev.Next = node.Next;
                node.Next.Prev = node.Prev;

                if (node == Head) Head = node.Next;
                if (node == Tail) Tail = node.Prev;

                node.Next = null;
                node.Prev = null;
            }
            Count--;
        }

        public void Print(string title = "List")
        {
            Console.Write($"{title}: ");
            if (Head == null)
            {
                Console.WriteLine("(empty)");
                return;
            }
            Node current = Head;
            do
            {
                Console.Write($"{current.Value:F2}");
                current = current.Next;
                if (current != Head) Console.Write(" -> ");
            } while (current != Head);
            Console.WriteLine("  (circular)");
        }

        public void PrintReverse(string title = "Reverse list")
        {
            Console.Write($"{title}: ");
            if (Tail == null)
            {
                Console.WriteLine("(empty)");
                return;
            }
            Node current = Tail;
            do
            {
                Console.Write($"{current.Value:F2}");
                current = current.Prev;
                if (current != Tail) Console.Write(" <- ");
            } while (current != Tail);
            Console.WriteLine("  (circular)");
        }

        // ==================== MERGE SORT ====================

        public void MergeSort()
        {
            if (Head == null || Count <= 1)
                return;

            Head.Prev = null;
            Tail.Next = null;

            Head = MergeSortRecursive(Head);

            Node current = Head;
            while (current.Next != null)
                current = current.Next;
            Tail = current;

            Head.Prev = Tail;
            Tail.Next = Head;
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
            CircularDoublyLinkedList list = new CircularDoublyLinkedList();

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