namespace Zoo;

public static class Utils
{
    private const int NumberOfAttempts = 10;

    private static readonly Random Random = new Random();

    internal static int GetRandomNumber(int min, int max) => Random.Next(min, max);

    internal static int ReadNumber()
    {
        var count = 0;

        while (count >= NumberOfAttempts)
        {
            if (int.TryParse(Console.ReadLine(), out int userInput) && userInput >= 0)
            {
                return userInput;
            }
            else
            {
                Console.WriteLine("Число должно быть больше или равно нулю!.");

                count++;
            }
        }

        throw new ArgumentException("Превышено количество попыток ввода!");
    }
}