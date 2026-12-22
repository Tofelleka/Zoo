namespace Zoo;

public static class Utils
{
    private static readonly Random Random = new Random();

    internal static int GetRandomNumber(int min, int max) => Random.Next(min, max);

    internal static int ReadNumber()
    {
        var number = -1;

        while (number < 0)
        {
            if (int.TryParse(Console.ReadLine(), out int userInput) && userInput >= 0)
            {
                number = userInput;
            }
            else
            {
                Console.WriteLine("Требуется положительное число или 0.");
            }
        }

        return number;
    }
}