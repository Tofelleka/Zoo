namespace Zoo.Tests;

public class CreatorTests
{
    [Fact]
    public void Constructor_DoesNotThrow()
    {
        var exception = Record.Exception(() => { _ = new Creator(); });

        Assert.Null(exception);
    }
}
