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
                
                // Вызываем MergeSort вместо HeapSort
                List<int> numbers = Sorter.MergeSort(input);
                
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
        public static List<int> MergeSort(string input)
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

            // Запускаем рекурсивную сортировку
            return MergeSortRecursive(array);
        }

        // Рекурсивное деление массива пополам
        private static List<int> MergeSortRecursive(List<int> array)
        {
            if (array.Count <= 1)
                return array;

            int mid = array.Count / 2;

            // Делим список на левую и правую части
            List<int> left = array.GetRange(0, mid);
            List<int> right = array.GetRange(mid, array.Count - mid);

            // Рекурсивно сортируем обе части и сливаем их
            left = MergeSortRecursive(left);
            right = MergeSortRecursive(right);

            return Merge(left, right);
        }

        // Слияние двух отсортированных списков в один
        private static List<int> Merge(List<int> left, List<int> right)
        {
            var result = new List<int>(left.Count + right.Count);
            int leftIndex = 0;
            int rightIndex = 0;

            // Сравниваю элементы из обоих списков и добавляем меньший
            while (leftIndex < left.Count && rightIndex < right.Count)
            {
                if (left[leftIndex] <= right[rightIndex])
                {
                    result.Add(left[leftIndex]);
                    leftIndex++;
                }
                else
                {
                    result.Add(right[rightIndex]);
                    rightIndex++;
                }
            }

            // Дописываю остатки из левого списка (если есть)
            while (leftIndex < left.Count)
            {
                result.Add(left[leftIndex]);
                leftIndex++;
            }

            // Дописываю остатки из правого списка (если есть)
            while (rightIndex < right.Count)
            {
                result.Add(right[rightIndex]);
                rightIndex++;
            }

            return result;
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
    }
}
