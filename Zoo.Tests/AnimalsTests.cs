using Zoo.Animals;

namespace Zoo.Tests;

public class AnimalsTests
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
        var factory = new AnimalFactory(Enum.GetValues<Gender>());
        
        Assert.Throws<ArgumentException>(() =>
            factory.CreateAnimal((AnimalType)999, new Random()));
    }
    
    [Fact]
    public void Configurations_CoverAllEnumValues()
    {
        AnimalType[] listType  = Enum.GetValues<AnimalType>();

        foreach (var type in listType)
        {
            Assert.True(AnimalConfigurations.Animals.ContainsKey(type));
        }
    }
}