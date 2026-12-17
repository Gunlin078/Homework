using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Homework
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            try { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); } catch { }

            try
            {
                Console.InputEncoding = Encoding.UTF8;
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch (IOException) { }

            string path = args.Length > 0 ? args[0] : "input.txt";
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл не найден: {Path.GetFullPath(path)}");
                return;
            }

            var table = new ChainHashTable();
            long totalWords = 0;

            try
            {
                Encoding fileEncoding = DetectEncoding(path);
                using var reader = new StreamReader(path, fileEncoding, detectEncodingFromByteOrderMarks: true);
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    foreach (string word in Tokenizer.EnumerateWords(line))
                    {
                        table.Add(word);
                        totalWords++;
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
                return;
            }

            Console.WriteLine($"Файл: {Path.GetFullPath(path)}");
            Console.WriteLine($"Всего слов: {totalWords}");
            Console.WriteLine($"Различных слов: {table.Count}");
            Console.WriteLine($"Корзин в таблице: {table.Capacity}");
            Console.WriteLine($"Коэффициент заполнения: {table.LoadFactor:F3}");
            Console.WriteLine($"Коллизий: {table.CollisionCount}");
            Console.WriteLine($"Максимальная длина цепочки: {table.MaxChainLength}");
            Console.WriteLine();

            Console.WriteLine("Содержимое таблицы (индекс корзины: слово(частота) -> ...):");
            table.Dump(Console.Out);

            Console.WriteLine();
            Console.WriteLine("Поиск: вводите слова (пустая строка — выход).");
            while (true)
            {
                Console.Write("> ");
                string? query = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(query)) break;

                string? key = Tokenizer.EnumerateWords(query).FirstOrDefault();
                if (key is null) continue;

                Console.WriteLine(table.TryGet(key, out int count)
                    ? $"  «{key}» — частота {count}"
                    : $"  «{key}» не найдено");
            }
        }

        private static Encoding DetectEncoding(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            var buf = new byte[4096];
            int read = fs.Read(buf, 0, buf.Length);

            if (read >= 3 && buf[0] == 0xEF && buf[1] == 0xBB && buf[2] == 0xBF)
                return new UTF8Encoding(true);
            if (read >= 2 && buf[0] == 0xFF && buf[1] == 0xFE) return Encoding.Unicode;
            if (read >= 2 && buf[0] == 0xFE && buf[1] == 0xFF) return Encoding.BigEndianUnicode;

            int len = read;
            if (read == buf.Length)
            {
                int back = 0;
                while (back < 3 && len > 0 && (buf[len - 1] & 0xC0) == 0x80) { len--; back++; }
                if (len > 0 && (buf[len - 1] & 0x80) != 0) len--;
            }

            try
            {
                new UTF8Encoding(false, true).GetString(buf, 0, len);
                return new UTF8Encoding(false);
            }
            catch (DecoderFallbackException)
            {
                try { return Encoding.GetEncoding(1251); }
                catch (NotSupportedException) { return Encoding.Latin1; }
            }
        }
    }

    internal static class Tokenizer
    {
        // Слова — только последовательности букв (латиница + кириллица), в нижнем регистре.
        public static IEnumerable<string> EnumerateWords(string line)
        {
            var sb = new StringBuilder();
            foreach (char ch in line)
            {
                if (char.IsLetter(ch))
                    sb.Append(char.ToLowerInvariant(ch));
                else if (sb.Length > 0)
                {
                    yield return sb.ToString();
                    sb.Clear();
                }
            }
            if (sb.Length > 0)
                yield return sb.ToString();
        }
    }

    // Хеш-таблица с наложением: коллизии разрешаются цепочками (связными списками).
    internal sealed class ChainHashTable
    {
        private sealed class Node
        {
            public readonly string Key;
            public int Count;
            public Node? Next;
            public Node(string key) { Key = key; Count = 1; }
        }

        private Node?[] _buckets;
        private int _count;
        private const double MaxLoadFactor = 0.75;

        public ChainHashTable(int initialCapacity = 17)
        {
            _buckets = new Node?[NextPrime(initialCapacity)];
        }

        public int Capacity => _buckets.Length;
        public int Count => _count;
        public double LoadFactor => (double)_count / _buckets.Length;

        // Полиномиальный хеш: h = Σ c_i * 31^(n-1-i) (mod m), без переполнений.
        private int IndexOf(string key)
        {
            uint m = (uint)_buckets.Length;
            uint h = 0;
            foreach (char c in key)
                h = (h * 31u + c) % m;
            return (int)h;
        }

        public void Add(string key)
        {
            int idx = IndexOf(key);
            for (Node? n = _buckets[idx]; n is not null; n = n.Next)
            {
                if (n.Key == key) { n.Count++; return; }
            }

            _buckets[idx] = new Node(key) { Next = _buckets[idx] };
            _count++;

            // Таблица растёт динамически — файл может быть каким угодно большим
            if (LoadFactor > MaxLoadFactor)
                Rehash(NextPrime(_buckets.Length * 2));
        }

        public bool TryGet(string key, out int count)
        {
            for (Node? n = _buckets[IndexOf(key)]; n is not null; n = n.Next)
            {
                if (n.Key == key) { count = n.Count; return true; }
            }
            count = 0;
            return false;
        }

        private void Rehash(int newCapacity)
        {
            Node?[] old = _buckets;
            _buckets = new Node?[newCapacity];
            foreach (Node? head in old)
            {
                Node? n = head;
                while (n is not null)
                {
                    Node? next = n.Next;
                    int idx = IndexOf(n.Key);
                    n.Next = _buckets[idx];
                    _buckets[idx] = n;
                    n = next;
                }
            }
        }

        public int CollisionCount
        {
            get
            {
                int collisions = 0;
                foreach (Node? head in _buckets)
                {
                    int len = 0;
                    for (Node? n = head; n is not null; n = n.Next) len++;
                    if (len > 1) collisions += len - 1;
                }
                return collisions;
            }
        }

        public int MaxChainLength
        {
            get
            {
                int max = 0;
                foreach (Node? head in _buckets)
                {
                    int len = 0;
                    for (Node? n = head; n is not null; n = n.Next) len++;
                    if (len > max) max = len;
                }
                return max;
            }
        }

        public void Dump(TextWriter w)
        {
            for (int i = 0; i < _buckets.Length; i++)
            {
                Node? head = _buckets[i];
                if (head is null) continue;
                w.Write($"[{i,3}] ");
                for (Node? n = head; n is not null; n = n.Next)
                    w.Write($"{n.Key}({n.Count}) -> ");
                w.WriteLine("null");
            }
        }

        private static int NextPrime(int n)
        {
            if (n < 2) return 2;
            if (n % 2 == 0) n++;
            while (!IsPrime(n)) n += 2;
            return n;
        }

        private static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n % 2 == 0) return n == 2;
            for (int d = 3; (long)d * d <= n; d += 2)
                if (n % d == 0) return false;
            return true;
        }
    }
}