using Zoo.Animals;

namespace Zoo.Tests;

public class AnimalsTest
{
    [Theory]
    [InlineData("", "")]
    [InlineData(" ", " ")]
    [InlineData(null, null)]
    public void TestNameAndSoundWhenNullOrEmpty(string? name, string? sound)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Animal(name!, sound!, Gender.Male));
    }

    [Fact]
    public void CreateAnimal_UnknownType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            AnimalFactory.CreateAnimal((AnimalType)999));
    }
}