namespace zad5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 2, 5, 2, 8, 5, 10, 8, 3, 2 };

            var result = numbers.Distinct().OrderBy(x => x);

            Console.WriteLine("Различни числа:");

            foreach (int number in result)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine($"Брой: {result.Count()}");
        }
    }
}
