namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] data = { 14, 3, 20, 8, 11 };

            var ascending = data.OrderBy(x => x);
            var descending = data.OrderByDescending(x => x);

            Console.WriteLine("Възходящ ред:");

            foreach (int number in ascending)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("Низходящ ред:");

            foreach (int number in descending)
            {
                Console.WriteLine(number);
            }
        }
    }
}
