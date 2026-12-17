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
                Console.WriteLine($"File not found: {Path.GetFullPath(path)}");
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
                Console.WriteLine($"Error reading file: {ex.Message}");
                return;
            }

            Console.WriteLine($"File: {Path.GetFullPath(path)}");
            Console.WriteLine($"Total words: {totalWords}");
            Console.WriteLine($"Distinct words: {table.Count}");
            Console.WriteLine($"Buckets in table: {table.Capacity}");
            Console.WriteLine($"Load factor: {table.LoadFactor:F3}");
            Console.WriteLine($"Collisions: {table.CollisionCount}");
            Console.WriteLine($"Max chain length: {table.MaxChainLength}");
            Console.WriteLine();

            Console.WriteLine("Table contents (bucket index: word(count) -> ...):");
            table.Dump(Console.Out);

            Console.WriteLine();
            Console.WriteLine("Search: enter words (empty line to exit).");
            while (true)
            {
                Console.Write("> ");
                string? query = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(query)) break;

                string? key = Tokenizer.EnumerateWords(query).FirstOrDefault();
                if (key is null) continue;

                Console.WriteLine(table.TryGet(key, out int count)
                    ? $"  \"{key}\" — frequency {count}"
                    : $"  \"{key}\" not found");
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

    // Хеш-таблица с наложением: коллизии разрешаются связными списками
    internal sealed class ChainHashTable
    {
        private sealed class Entry
        {
            public readonly string Key;
            public int Count;

            public Entry(string key)
            {
                Key = key;
                Count = 1;
            }
        }

        private List<Entry>?[] _buckets;
        private int _count;
        private const double MaxLoadFactor = 0.75;

        public ChainHashTable(int initialCapacity = 17)
        {
            _buckets = new List<Entry>?[NextPrime(initialCapacity)];
        }

        public int Capacity => _buckets.Length;
        public int Count => _count;
        public double LoadFactor => (double)_count / _buckets.Length;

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
            List<Entry> list = _buckets[idx] ??= new List<Entry>();

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Key == key)
                {
                    list[i].Count++;
                    return;
                }
            }

            list.Add(new Entry(key));
            _count++;

            if (LoadFactor > MaxLoadFactor)
                Rehash(NextPrime(_buckets.Length * 2));
        }

        public bool TryGet(string key, out int count)
        {
            List<Entry>? list = _buckets[IndexOf(key)];
            if (list is not null)
            {
                foreach (Entry e in list)
                {
                    if (e.Key == key)
                    {
                        count = e.Count;
                        return true;
                    }
                }
            }

            count = 0;
            return false;
        }

        private void Rehash(int newCapacity)
        {
            List<Entry>?[] old = _buckets;
            _buckets = new List<Entry>?[newCapacity];

            foreach (List<Entry>? list in old)
            {
                if (list is null) continue;

                foreach (Entry e in list)
                {
                    int idx = IndexOf(e.Key);
                    List<Entry> target = _buckets[idx] ??= new List<Entry>();
                    target.Add(e);
                }
            }
        }

        public int CollisionCount
        {
            get
            {
                int collisions = 0;
                foreach (List<Entry>? list in _buckets)
                {
                    if (list is not null && list.Count > 1)
                        collisions += list.Count - 1;
                }
                return collisions;
            }
        }

        public int MaxChainLength
        {
            get
            {
                int max = 0;
                foreach (List<Entry>? list in _buckets)
                {
                    if (list is not null && list.Count > max)
                        max = list.Count;
                }
                return max;
            }
        }

        public void Dump(TextWriter w)
        {
            for (int i = 0; i < _buckets.Length; i++)
            {
                List<Entry>? list = _buckets[i];
                if (list is null || list.Count == 0) continue;

                w.Write($"[{i,3}] ");
                foreach (Entry e in list)
                    w.Write($"{e.Key}({e.Count}) -> ");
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