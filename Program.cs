namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers — and only numbers — separated by spaces");
            while (true)
            {
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                    break;

                List<int> numbers = Sorter.MergeSort(input);

                if (numbers.Count == 0)
                {
                    Console.WriteLine("No valid numbers found. Try again");
                    continue;
                }

                Console.WriteLine(string.Join(" ", numbers));
            }
        }
    }

    public static class Sorter
    {
        public static List<int> MergeSort(string input)
        {
            var segments = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var array = new List<int>();

            foreach (var segment in segments)
            {
                if (!HasExtraCharacters(segment) && int.TryParse(segment, out int number))
                {
                    array.Add(number);
                }
            }

            if (array.Count <= 1)
                return array;

            return MergeSortRecursive(array);
        }

        private static List<int> MergeSortRecursive(List<int> list)
        {
            if (list.Count <= 1)
                return list;

            int mid = list.Count / 2;

            List<int> left = list.GetRange(0, mid);
            List<int> right = list.GetRange(mid, list.Count - mid);

            return Merge(MergeSortRecursive(left), MergeSortRecursive(right));
        }

        private static List<int> Merge(List<int> left, List<int> right)
        {
            var result = new List<int>(left.Count + right.Count);
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (left[i] <= right[j])
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }

            while (i < left.Count)
            {
                result.Add(left[i]);
                i++;
            }

            while (j < right.Count)
            {
                result.Add(right[j]);
                j++;
            }

            return result;
        }

        public static bool HasExtraCharacters(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true;

            int start = 0;
            if (input[0] == '-')
            {
                if (input.Length == 1)
                    return true;
                start = 1;
            }

            for (int i = start; i < input.Length; i++)
            {
                if (input[i] < '0' || input[i] > '9')
                    return true;
            }
            return false;
        }

    }
}
