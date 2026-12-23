using Zoo.Animals;

namespace Zoo.Tests;

public class AnimalsTest
{
    [Theory]
    [InlineData(null, "Рык")]
    [InlineData("", "Рык")]
    [InlineData(" ", "Рык")]
    [InlineData("Лев", null)]
    [InlineData("Лев", "")]
    [InlineData("Лев", " ")]
    public void TestNameAndSoundWhenNullOrEmpty(string? name, string? sound)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Animal(name!, sound!, Gender.Male));
    }

    [Fact]
    public void CreateAnimal_UnknownType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            AnimalFactory.CreateAnimal((AnimalType)999, Gender.Female));
    }
    
    [Fact]
    public void EqualTypeAndConfiguration()
    {
        AnimalType[] listType  = Enum.GetValues<AnimalType>();

        foreach (var type in listType)
        {
            Assert.True(AnimalConfigurations.Animals.ContainsKey(type));
        }
    }
}