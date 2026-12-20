namespace zad7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 12, 5, 18, 7, 24, 9, 30, 11 };

            bool hasNumber = numbers.Any(x => x > 25);
            bool allPositive = numbers.All(x => x > 0);

            Console.WriteLine($"Има ли число над 25: {hasNumber}");
            Console.WriteLine($"Всички числа ли са положителни: {allPositive}");
        }
    }
}
