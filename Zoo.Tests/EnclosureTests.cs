using Zoo.Enclosures;
using Zoo.Animals;

namespace Zoo.Tests;

public class EnclosureTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData(" ", " ")]
    [InlineData(null, null)]
    public void TestNameAndDescriptionWhenNullOrEmpty(string? name, string? description)
    {
        var list = new List<Animal>
        {
            { new Animal("1", "1", Gender.Male) }
        };

        Assert.ThrowsAny<ArgumentException>(() =>
            new Enclosure(name!, description!, list));
    }

    [Fact]
    public void ListIsNull()
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Enclosure("1", "1", null));
    }

    [Fact]
    public void ListIsEmpty()
    {
        var list = new List<Animal>();

        Assert.ThrowsAny<ArgumentException>(() =>
            new Enclosure("1", "1", list));
    }

    [Fact]
    public void ListIsFull()
    {
        var list = new List<Animal>();

        for (int i = 0; i <= EnclosureConfigurations.MaxCapacity; i++)
        {
            list.Add(new Animal("1", "1", Gender.Male));
        }

        Assert.ThrowsAny<ArgumentException>(() =>
            new Enclosure("1", "1", list));
    }

    [Fact]
    public void CountByGenderIsWork()
    {
        var list = new List<Animal>();

        for (int i = 0; i < 5; i++)
        {
            list.Add(new Animal("1", "1", Gender.Male));
        }

        var enclosure = new Enclosure("1", "1", list);
        
        Assert.Equal(5, enclosure.CountByGender(Gender.Male));
    }
}