namespace Zoo;

internal static class Utils
{
    internal static int? ReadNumber()
    {
        while (true)
        {
            var userInput = Console.ReadLine();

            if (userInput == null)
            {
                return null;
            }

            if (int.TryParse(userInput, out var number) && number >= 0)
            {
                return number;
            }
            else
            {
                Console.WriteLine("Введите целое неотрицательное число!");
            }
        }
    }
}