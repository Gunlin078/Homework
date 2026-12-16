using System;
using System.Collections.Generic;
using System.Linq;

namespace Homework
{
    internal class Program
    {
        // Сколько чисел сортируется в памяти за один проход (аналог объёма ОЗУ).
        private const int RUN_SIZE = 4;

        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers—and only numbers—separated by spaces");
            while (true)
            {
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) break;

                var numbers = new List<int>();
                foreach (var seg in input.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    if (!HasExtraCharacters(seg))
                        numbers.Add(int.Parse(seg));

                if (numbers.Count == 0)
                {
                    Console.WriteLine("No valid numbers found. Try again");
                    continue;
                }

                Console.WriteLine($"\n=== Обработка {numbers.Count} чисел ===");
                var sorted = ExternalMultiPhaseSort(numbers);

                Console.WriteLine("Отсортированный результат:");
                foreach (var n in sorted) Console.Write(n + " ");
                Console.WriteLine("\n");
            }
        }

        private static bool HasExtraCharacters(string input)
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
                if (c < '0' || c > '9') return true;
            }
            return false;
        }

        // Внешняя многофазная сортировка:
        // серии из памяти -> распределение по Фибоначчи на два файла ->
        // попарное слияние с чередованием ролей трёх файлов.
        // null в списке серий обозначает пустышку, расходуемую в первой фазе.
        private static List<int> ExternalMultiPhaseSort(List<int> numbers)
        {
            var runs = new List<List<int>>();
            for (int i = 0; i < numbers.Count; i += RUN_SIZE)
            {
                int len = Math.Min(RUN_SIZE, numbers.Count - i);
                var run = numbers.GetRange(i, len);
                run.Sort();
                runs.Add(run);
                Console.WriteLine($"  Серия {runs.Count}: [{string.Join(", ", run)}]");
            }

            int runCount = runs.Count;
            if (runCount <= 1)
                return runs.Count > 0 ? runs[0] : new List<int>();

            Console.WriteLine($"\nВсего серий: {runCount}");

            var fib = new List<int> { 0, 1 };
            while (fib[^1] < runCount)
                fib.Add(fib[^1] + fib[^2]);

            int nIdx = fib.Count - 1;
            int Fk1 = fib[nIdx];
            int Fk  = fib[nIdx - 1];
            int Fkm1 = fib[nIdx - 2];

            // Пустышки дополняют A до F(k), чтобы на A и B пришлось F(k) и F(k-1) серий.
            int dummies = Fk1 - runCount;
            int aReal   = Fk - dummies;
            int bReal   = Fkm1;

            Console.WriteLine($"  Фибоначчи: F(k+1)={Fk1}, F(k)={Fk}, F(k-1)={Fkm1}");
            Console.WriteLine($"  Распределение: A = {aReal} серий (+{dummies} пустышек), B = {bReal} серий");

            var fileA = new List<List<int>?>();
            var fileB = new List<List<int>?>();
            var fileC = new List<List<int>?>();

            for (int i = 0; i < dummies; i++)
                fileA.Add(null);

            int idx = 0;
            for (int i = 0; i < aReal; i++) fileA.Add(runs[idx++]);
            for (int i = 0; i < bReal; i++) fileB.Add(runs[idx++]);

            var files = new List<List<List<int>?>> { fileA, fileB, fileC };
            string[] names = { "A", "B", "C" };

            int outputIdx = 2;
            int input1Idx = 0;
            int input2Idx = 1;
            int phase = 0;

            while (true)
            {
                int totalReal = files.Sum(f => f.Count(r => r != null));
                if (totalReal <= 1) break;

                phase++;
                Console.WriteLine($"\nФаза {phase}:");
                Console.WriteLine($"  До:      A={CountReal(files[0])}, B={CountReal(files[1])}, C={CountReal(files[2])}");
                Console.WriteLine($"  Входы:   {names[input1Idx]} и {names[input2Idx]}  ->  Выход: {names[outputIdx]}");

                var input1 = files[input1Idx];
                var input2 = files[input2Idx];
                var output = files[outputIdx];

                int merges = 0;
                while (input1.Count > 0 && input2.Count > 0)
                {
                    var r1 = input1[0]; input1.RemoveAt(0);
                    var r2 = input2[0]; input2.RemoveAt(0);
                    output.Add(MergeRuns(r1, r2));
                    merges++;
                }

                Console.WriteLine($"  Слияний: {merges}");
                Console.WriteLine($"  После:   A={CountReal(files[0])}, B={CountReal(files[1])}, C={CountReal(files[2])}");

                // Опустевший файл становится выходным на следующей фазе — суть многофазности.
                int emptyIdx = -1;
                for (int i = 0; i < 3; i++)
                    if (files[i].Count == 0) { emptyIdx = i; break; }

                if (emptyIdx == -1)
                    throw new InvalidOperationException("Многофазное слияние застряло: нет пустого файла.");

                outputIdx = emptyIdx;
                input1Idx = (emptyIdx + 1) % 3;
                input2Idx = (emptyIdx + 2) % 3;
            }

            foreach (var f in files)
                if (f.Count > 0)
                {
                    var r = f[0];
                    if (r is not null) return r;
                }

            return new List<int>();
        }

        private static int CountReal(List<List<int>?> f) => f.Count(r => r != null);

        private static List<int> MergeRuns(List<int>? run1, List<int>? run2)
        {
            if (run1 == null) return run2 == null ? new List<int>() : new List<int>(run2);
            if (run2 == null) return new List<int>(run1);

            var result = new List<int>(run1.Count + run2.Count);
            int i = 0, j = 0;
            while (i < run1.Count && j < run2.Count)
                result.Add(run1[i] <= run2[j] ? run1[i++] : run2[j++]);
            while (i < run1.Count) result.Add(run1[i++]);
            while (j < run2.Count) result.Add(run2[j++]);
            return result;
        }
    }
}