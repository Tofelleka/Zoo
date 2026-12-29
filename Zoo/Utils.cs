namespace Zoo;

internal static class Utils
{
    internal static int? ReadNumber() => ReadNumber(Console.In, Console.Out);

    internal static int? ReadNumber(TextReader input, TextWriter output)
    {
        while (true)
        {
            var userInput = input.ReadLine();

            if (userInput is null)
            {
                return null;
            }

            if (int.TryParse(userInput, out var number) && number >= 0)
            {
                return number;
            }

            output.WriteLine("Введите целое неотрицательное число!");
        }
    }
}