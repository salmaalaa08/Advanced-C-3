namespace Advanced03
{
    class Program
    {
        static void Main()
        {
            #region Student Grade Manager
            List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades.First()}");
            Console.WriteLine($"Last: {grades.Last()}");
            grades.Sort();
            Console.WriteLine("Sorted: " + string.Join(", ", grades));
            var above90 = grades.FirstOrDefault(g => g > 90);
            Console.WriteLine($"First > 90: {above90}");
            var failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine("Failing: " + string.Join(", ", failing));
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("After Remove: " + string.Join(", ", grades));
            Console.WriteLine($"Has 100: {grades.Contains(100)}");
            var gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine(string.Join(" | ", gradeStrings));
            #endregion

            #region LeaderBoard
            SortedDictionary<int, string> leaderboard = new()
            {
                {500, "Ahmed"},
                {200, "Sara"},
                {800, "Ali"},
                {350, "Mona"}
            };
            foreach (var item in leaderboard)
                Console.WriteLine($"{item.Key} = {item.Value}");
            Console.WriteLine($"First Key: {leaderboard.First().Key}");
            Console.WriteLine($"First Value: {leaderboard.First().Value}");
            Console.WriteLine($"Has 500: {leaderboard.ContainsKey(500)}");
            leaderboard.TryGetValue(999, out string player);
            Console.WriteLine(player ?? "Not Found");
            leaderboard.Remove(200);
            Console.WriteLine("After Remove:");
            foreach (var item in leaderboard)
                Console.WriteLine($"{item.Key} = {item.Value}");
            #endregion

            #region Phone Book
            Dictionary<string, string> phoneBook = new()
            {
                {"Ahmed", "123"},
                {"Sara", "456"},
                {"Ali", "789"},
                {"Mona", "111"}
            };
            phoneBook["John"] = "999";
            try
            {
                phoneBook.Add("Ahmed", "000");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            bool added = phoneBook.TryAdd("Ahmed", "000");
            Console.WriteLine($"TryAdd success: {added}");
            Console.WriteLine(phoneBook.ContainsKey("Omar") ? "Found" : "Not Found");
            Console.WriteLine(phoneBook.GetValueOrDefault("Omar", "Not Found"));
            Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
            #endregion

            #region Unique Email Validator
            HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase)
            {
                "ahmed@test.com",
                "AHMED@test.com",
                "sara@test.com",
                "Sara@Test.Com"
            };
            Console.WriteLine($"Count: {emails.Count}");
            HashSet<int> A = new() {1,2,3,4,5};
            HashSet<int> B = new() {4,5,6,7,8};
            var union = new HashSet<int>(A);
            union.UnionWith(B);
            Console.WriteLine("Union: " + string.Join(", ", union));
            var intersect = new HashSet<int>(A);
            intersect.IntersectWith(B);
            Console.WriteLine("Intersect: " + string.Join(", ", intersect));
            var except = new HashSet<int>(A);
            except.ExceptWith(B);
            Console.WriteLine("Except: " + string.Join(", ", except));
            Console.WriteLine(new HashSet<int> {1,2}.IsSubsetOf(A));
            #endregion

            #region Print Queue Simulator
            Queue<string> queue = new();
            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");
            Console.WriteLine(string.Join(", ", queue));
            Console.WriteLine($"Count: {queue.Count}");
            Console.WriteLine($"Next: {queue.Peek()}");
            while (queue.Count > 0)
            {
                Console.WriteLine($"Printing: {queue.Dequeue()}");
            }
            bool result = queue.TryDequeue(out string doc);
            Console.WriteLine($"TryDequeue success: {result}");
            #endregion

            #region Browser History
            Stack<string> history = new();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");
            Console.WriteLine($"Current: {history.Peek()}");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Leaving: {history.Pop()}");
            }
            Console.WriteLine($"Now at: {history.Peek()}");
            history.Clear();
            bool popped = history.TryPop(out string page);
            Console.WriteLine($"TryPop success: {popped}");
            #endregion
        }
    }
}