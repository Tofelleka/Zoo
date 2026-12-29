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
        var factory = new AnimalFactory(new Random());

        Assert.Throws<ArgumentException>(() =>
            factory.CreateAnimal((AnimalType)999));
    }

    [Fact]
    public void Configurations_CoverAllEnumValues()
    {
        AnimalType[] listType = Enum.GetValues<AnimalType>();

        foreach (var type in listType)
        {
            Assert.True(AnimalConfigurations.Animals.ContainsKey(type));
        }
    }

    [Theory]
    [InlineData("Лев", "Р-р-р!", AnimalType.Lion)]
    [InlineData("Волк", "Аууууууфф", AnimalType.Wolf)]
    [InlineData("Утка", "Кря-кря", AnimalType.Drake)]
    [InlineData("Ворона", "Кар-кар", AnimalType.Crow)]
    public void ConfaUndAnimal(string name, string sound, AnimalType type)
    {
        var data = AnimalConfigurations.Animals[type];

        Assert.True(string.Equals(name, data.name) && string.Equals(sound, data.sound));
    }

    [Fact]
    public void GenderInGenders()
    {
        Gender[] gender = Enum.GetValues<Gender>();

        var factory = new AnimalFactory(new Random());

        var count = 0;
        
        for(var i = 0; i < 10; i++)
        {
            var temp = factory.CreateAnimal(AnimalType.Lion);

            if (gender.Contains(temp.Gender))
            {
                count++;
            }
        }
        
        Assert.Equal(10, count);
    }
}