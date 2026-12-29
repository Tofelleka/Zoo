using System.IO;

namespace Zoo.Tests;

public class UtilsTests
{
    [Fact]
    public void ReadNumber_ValidInput_ReturnsNumber()
    {
        using var input = new StringReader("42\n");
        using var output = new StringWriter();

        var result = Utils.ReadNumber(input, output);

        Assert.Equal(42, result);
    }

    [Fact]
    public void ReadNumber_InvalidThenValid_SkipsInvalidInput()
    {
        using var input = new StringReader("abc\n-5\n7\n");
        using var output = new StringWriter();

        var result = Utils.ReadNumber(input, output);

        Assert.Equal(7, result);
        Assert.Contains("неотрицательное", output.ToString());
    }

    [Fact]
    public void ReadNumber_EndOfInput_ReturnsNull()
    {
        using var input = new StringReader("");
        using var output = new StringWriter();

        var result = Utils.ReadNumber(input, output);

        Assert.Null(result);
    }
}
