namespace LINQLAMBDADOMASHNA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 5, 12, 8, 20, 3, 15 };

            var result = numbers.Where(x => x > 10);

            Console.WriteLine("Числа по-големи от 10:");

            foreach (int number in result)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine($"Брой: {result.Count()}");
        }
    }
}
