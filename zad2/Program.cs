namespace zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 5, 12, 8, 20, 3, 15 };

            var evenNumbers = numbers.Where(x => x % 2 == 0);

            Console.WriteLine("Четни числа:");

            foreach (int number in evenNumbers)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine($"Сума: {evenNumbers.Sum()}");
        }
    }
}
