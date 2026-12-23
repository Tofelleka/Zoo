namespace Zoo;

public static class Utils
{
    private const int NumberOfAttempts = 10;

    private static readonly Random Random = new Random();

    internal static int GetRandomNumber(int min, int max) => Random.Next(min, max);

    internal static int ReadNumber()
    {
        while (true)
        {
            var userInput = Console.ReadLine();

            if (userInput == null)
            {
                throw new Exception("Консоль ввода вернула null!");
            }

            if (int.TryParse(Console.ReadLine(), out var number) && number >= 0)
            {
                return number;
            }
            else
            {
                Console.WriteLine("Число должно быть больше или равно нулю!.");
            }
        }
    }
}