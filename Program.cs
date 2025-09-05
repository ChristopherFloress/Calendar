namespace RadioScheduler
{
    // Enum for content types
    public enum ContentType
    {
        Music,
        Reportage,
        LiveSession
    }

    // Base class for all content
    public abstract class Content
    {
        private static int _nextId = 1;
        public int Id { get; set; }
        public ContentType Type { get; set; }
        public string Title { get; set; }
        public TimeSpan Duration { get; set; } // Duration of content
        public TimeSpan StartTime { get; set; } // Start time in the day

        protected Content()
        {
            Id = _nextId++;
        }
    }

    // Pre-recorded reportage
    public class Reportage : Content
    {
        public Reportage(string title, TimeSpan duration, TimeSpan startTime)
            : base()
        {
            Type = ContentType.Reportage;
            Title = title;
            Duration = duration;
            StartTime = startTime;
        }
    }

    // Live studio session
    public class LiveSession : Content
    {
        public string Host { get; set; }
        public bool HasGuest { get; set; }
        public string Studio => HasGuest ? "Studio 2 (Guest cost)" : "Studio 1";

        public LiveSession(string title, TimeSpan duration, TimeSpan startTime, string host, bool hasGuest)
            : base()
        {
            Type = ContentType.LiveSession;
            Title = title;
            Duration = duration;
            StartTime = startTime;
            Host = host;
            HasGuest = hasGuest;
        }
    }

    // Daily schedule
    public class DaySchedule
    {
        public DateTime Date { get; set; }
        public List<Content> Contents { get; set; } = new List<Content>();
    }

    class Program
    {
        static List<DaySchedule> weeklySchedule = new List<DaySchedule>();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Radio Station Scheduler ===");

            // Generate empty 7-day schedule
            DateTime today = DateTime.Today;
            for (int i = 0; i < 7; i++)
            {
                weeklySchedule.Add(new DaySchedule { Date = today.AddDays(i) });
            }

            RunMenu();
        }

        private static void RunMenu()
        {
            Console.WriteLine("=== Menu ===");
            Console.WriteLine("1. Search and Filter Schedule");
            Console.WriteLine("2. Print Schedule");
            Console.WriteLine("3. Exit");
            Console.Write("Please select an option: ");
            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    SearchAndFilterMenu();
                    break;
                case "2":
                    PrintFilteredSchedule(content => true); // Example predicate
                    break;
                case "3":
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

        // ... (other methods remain unchanged)

        private static void SearchAndFilterMenu()
        {
            while (true)
            {
                Console.WriteLine("\nSearch & Filter Menu:");
                Console.WriteLine("1. By Content Title");
                Console.WriteLine("2. By Host Name");
                Console.WriteLine("3. By Studio");
                Console.WriteLine("4. Back to Main Menu");
                Console.Write("Select an option: ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Enter content title (partial or full): ");
                        var title = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(title))
                            PrintFilteredSchedule(c => c.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
                        else
                            Console.WriteLine("Title cannot be empty.");
                        break;
                    case "2":
                        Console.Write("Enter host name (partial or full): ");
                        var host = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(host))
                            PrintFilteredSchedule(c =>
                                c is LiveSession ls && ls.Host.Contains(host, StringComparison.OrdinalIgnoreCase));
                        else
                            Console.WriteLine("Host name cannot be empty.");
                        break;
                    case "3":
                        Console.Write("Enter studio (e.g., Studio 1 or Studio 2): ");
                        var studio = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(studio))
                            PrintFilteredSchedule(c =>
                                c is LiveSession ls && ls.Studio.Contains(studio, StringComparison.OrdinalIgnoreCase));
                        else
                            Console.WriteLine("Studio cannot be empty.");
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        private static void PrintFilteredSchedule(Func<Content, bool> predicate)
        {
            bool found = false;
            foreach (var day in weeklySchedule)
            {
                // Replace this line:
                // var filtered = day.Contents.FindAll(predicate);
                // With the following:
                var filtered = day.Contents.Where(predicate).ToList();
                if (filtered.Count == 0) continue;

                found = true;
                Console.WriteLine($"\n📅 {day.Date:dddd, MMM d}");
                Console.WriteLine(new string('-', 25));

                // Sort by StartTime
                filtered.Sort((a, b) => a.StartTime.CompareTo(b.StartTime));
                foreach (var content in filtered)
                {
                    string line = content.Type switch
                    {
                        ContentType.Reportage =>
                            $"{content.StartTime:hh\\:mm} | Reportage: {content.Title} ({content.Duration.TotalHours:0.#}h) [ID:{content.Id}]",
                        ContentType.LiveSession =>
                            $"{content.StartTime:hh\\:mm} | Live Session: {content.Title} ({content.Duration.TotalHours:0.#}h) - " +
                            $"Studio {((content as LiveSession)?.HasGuest == true ? "2 (Guest cost)" : "1")} [ID:{content.Id}] Host: {(content as LiveSession)?.Host}",
                        _ => $"{content.StartTime:hh\\:mm} | {content.Title} ({content.Duration.TotalHours:0.#}h) [ID:{content.Id}]"
                    };
                    Console.WriteLine(line);
                }
            }
            if (!found)
                Console.WriteLine("No matching content found.");
        }
    }
}
 