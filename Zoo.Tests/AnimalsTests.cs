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
    public void Constructor_NameOrSoundNullOrWhiteSpace_ThrowsArgumentException(string? name, string? sound)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Animal(name!, sound!, Gender.Male));
    }

    [Fact]
    public void CreateAnimal_UnknownType_ThrowsArgumentException()
    {
        var factory = new AnimalFactory(new Random());

        Assert.Throws<ArgumentException>(() =>
            factory.CreateAnimal((AnimalType)999));
    }

    [Fact]
    public void Configurations_CoverAllEnumValues()
    {
        foreach (var type in Enum.GetValues<AnimalType>())
        {
            Assert.True(AnimalConfigurations.Animals.ContainsKey(type));
        }
    }

    [Theory]
    [InlineData(AnimalType.Lion)]
    [InlineData(AnimalType.Wolf)]
    [InlineData(AnimalType.Drake)]
    [InlineData(AnimalType.Crow)]
    public void CreateAnimal_KnownType_ReturnsAnimalFromConfiguration(AnimalType type)
    {
        var factory = new AnimalFactory(new Random());
        var expected = AnimalConfigurations.Animals[type];

        var animal = factory.CreateAnimal(type);

        Assert.Equal(expected.name, animal.Name);
        Assert.Equal(expected.sound, animal.Sound);
        Assert.Contains(animal.Gender, Enum.GetValues<Gender>());
    }
}
