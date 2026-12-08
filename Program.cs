namespace Homework
{
    internal class Program
    {        
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers—and only numbers—separated by spaces");
            while (true)
            {
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) break;
                
                // Вызываем QuickSort
                List<int> numbers = Sorter.QuickSort(input);
                
                if (numbers.Count == 0)
                {
                    Console.WriteLine("No valid numbers found. Try again");
                    continue;
                }

                foreach (var n in numbers)
                {
                    Console.Write(n + " "); 
                }
                Console.WriteLine();
            }
        }
    }

    public static class Sorter 
    {
        public static List<int> QuickSort(string input)
        {
            var segments = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var array = new List<int>();

            for (int i = 0; i < segments.Length; i++)
            {
                if (!HasExtraCharacters(segments[i]))
                {
                    array.Add(int.Parse(segments[i]));
                }
            }

            if (array.Count <= 1) return array;

            QuickSortRecursive(array, 0, array.Count - 1);

            return array;
        }

        private static void QuickSortRecursive(List<int> array, int left, int right)
        {
            if (left >= right)
                return;

            int pivotIndex = Partition(array, left, right);

            QuickSortRecursive(array, left, pivotIndex - 1);
            QuickSortRecursive(array, pivotIndex + 1, right);
        }

        // Схема Ломуто 
        private static int Partition(List<int> array, int left, int right)
        {
            int pivot = array[right];
            int i = left - 1;         // Индекс границы элементов меньших опорного

            for (int j = left; j < right; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    array.Swap(i, j);
                }
            }

            array.Swap(i + 1, right);
            return i + 1;
        }

        public static bool HasExtraCharacters(string input)
        {
            if (input.Length == 0) return true;
            
            int start = 0;
            if (input[0] == '-')
            {
                if (input.Length == 1) return true;
                start = 1;
            }

            for (int i = start; i < input.Length; i++)
            {
                char c = input[i];
                if (c < '0' || c > '9')
                {
                    return true;
                }
            }
            return false;
        }

        private static bool Swap<T>(this List<T> list, int index1, int index2)
        {
            (list[index1], list[index2]) = (list[index2], list[index1]);
            return true;
        }
    }
}
