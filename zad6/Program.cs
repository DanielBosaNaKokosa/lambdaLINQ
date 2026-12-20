namespace zad6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string> { "Ivan", "Maria", "Georgi", "Elena", "Petar", "Alexandra", "Mila" };

            var result = names.Where(x => x.Length > 5).OrderBy(x => x);

            Console.WriteLine("Имена с повече от 5 символа:");

            foreach (string name in result)
            {
                Console.WriteLine(name);
            }

            int count = names.Count(x => x.StartsWith("M"));

            Console.WriteLine($"Имена, започващи с M: {count}");
        }
    }
}
