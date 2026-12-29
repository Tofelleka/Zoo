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
        AnimalFactory _factory = new AnimalFactory(new Random());
        
        Assert.Throws<ArgumentException>(() =>
            _factory.CreateAnimal((AnimalType)999));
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