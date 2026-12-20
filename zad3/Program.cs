namespace zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> values = new List<int> { 2, 4, 6, 8 };

            var result = values.Select(x => x * 3);

            Console.WriteLine("Умножени по 3:");

            foreach (int number in result)
            {
                Console.WriteLine(number);
            }
        }
    }
}
