using Zoo.Enclosures;
using Zoo.Animals;

namespace Zoo.Tests;

public class EnclosureTests
{
    [Theory]
    [InlineData("Саванна", "")]
    [InlineData("Саванна", " ")]
    [InlineData("Саванна", null)]
    [InlineData("", "Пустыня")]
    [InlineData(" ", "Пустыня")]
    [InlineData(null, "Пустыня")]
    public void Constructor_NameOrDescriptionNullOrWhiteSpace_ThrowsArgumentException(string? name, string? description)
    {
        var list = new List<Animal>
        {
            { new Animal("1", "1", Gender.Male) }
        };

        Assert.ThrowsAny<ArgumentException>(() =>
            new Enclosure(name!, description!, list));
    }

    [Fact]
    public void Constructor_NullList_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Enclosure("1", "1", null!));
    }

    [Fact]
    public void Constructor_EmptyList_ThrowsArgumentException()
    {
        var list = new List<Animal>();

        Assert.Throws<ArgumentException>(() =>
            new Enclosure("1", "1", list));
    }

    [Fact]
    public void Constructor_MoreThanMaxCapacity_ThrowsArgumentOutOfRangeException()
    {
        var list = new List<Animal>();

        for (var i = 0; i <= EnclosureConfigurations.MaxCapacity; i++)
        {
            list.Add(new Animal("1", "1", Gender.Male));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Enclosure("1", "1", list));
    }

    [Fact]
    public void Constructor_MinCapacity_IsValid()
    {
        var animals = Enumerable.Range(0, EnclosureConfigurations.MinCapacity)
            .Select(_ => new Animal("Лев", "Р-р-р!", Gender.Male))
            .ToList();

        var enclosure = new Enclosure("Саванна", "Жаркая саванна", animals);

        Assert.Single(enclosure.GetAnimals());
    }

    [Fact]
    public void Constructor_MaxCapacity_IsValid()
    {
        var animals = Enumerable.Range(0, EnclosureConfigurations.MaxCapacity)
            .Select(_ => new Animal("Лев", "Р-р-р!", Gender.Male))
            .ToList();

        var enclosure = new Enclosure("Саванна", "Жаркая саванна", animals);

        Assert.Equal(EnclosureConfigurations.MaxCapacity, enclosure.GetAnimals().Count);
    }

    [Fact]
    public void CountByGender_ReturnsCountOfAnimalsWithGender()
    {
        var animals = new List<Animal>
        {
            new("Лев", "Р-р-р!", Gender.Male),
            new("Лев", "Р-р-р!", Gender.Male),
            new("Львица", "Р-р-р!", Gender.Female),
        };
        var enclosure = new Enclosure("Саванна", "Жаркая саванна", animals);

        Assert.Equal(2, enclosure.CountByGender(Gender.Male));
        Assert.Equal(1, enclosure.CountByGender(Gender.Female));
    }

    [Fact]
    public void Constructor_CopiesList_ExternalChangesDoNotAffectEnclosure()
    {
        var animals = new List<Animal> { new("Лев", "Р-р-р!", Gender.Male) };
        var enclosure = new Enclosure("Саванна", "Жаркая саванна", animals);

        animals.Add(new Animal("Волк", "У-у-у!", Gender.Male));

        Assert.Single(enclosure.GetAnimals());
    }

    [Fact]
    public void Configurations_CoverAllEnumValues()
    {
        EnclosureType[] listType = Enum.GetValues<EnclosureType>();

        foreach (var type in listType)
        {
            Assert.True(EnclosureConfigurations.Enclosures.ContainsKey(type));
        }
    }

    [Fact]
    public void CreateEnclosures_CreatesAllTypesWithConfiguredAnimals()
    {
        var random = new Random();
        var factory = new EnclosureFactory(random, new AnimalFactory(random));

        var enclosures = factory.CreateEnclosures();

        Assert.Equal(Enum.GetValues<EnclosureType>().Length, enclosures.Count);

        foreach (var enclosure in enclosures)
        {
            var configuration = EnclosureConfigurations.Enclosures.Values
                .Single(data => data.name == enclosure.Name);
            var expectedAnimalName = AnimalConfigurations.Animals[configuration.animalType].name;

            Assert.InRange(enclosure.GetAnimals().Count,
                EnclosureConfigurations.MinCapacity,
                EnclosureConfigurations.MaxCapacity);

            Assert.All(enclosure.GetAnimals(),
                animal => Assert.Equal(expectedAnimalName, animal.Name));
        }
    }
}