using Zoo.Animals;
using Zoo.Enclosures;

namespace Zoo.Tests;

public class ZooTests
{
    [Fact]
    public void Constructor_NullList_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Zoo(null!));
    }

    [Fact]
    public void Constructor_EmptyList_ThrowsArgumentOutOfRangeException()
    {
        var enclosures = new List<Enclosure>();

        Assert.Throws<ArgumentOutOfRangeException>(() => new Zoo(enclosures));
    }

    [Fact]
    public void Constructor_CopiesList_ExternalChangesDoNotAffectZoo()
    {
        var source = new List<Enclosure> { CreateEnclosure() };

        var zoo = new Zoo(source);
        source.Clear();

        Assert.Single(zoo.GetEnclosures());
    }

    [Fact]
    public void GetEnclosures_ReturnsCopy()
    {
        var zoo = new Zoo(new List<Enclosure> { CreateEnclosure() });

        var first = zoo.GetEnclosures();
        var second = zoo.GetEnclosures();

        Assert.NotSame(first, second);
        Assert.Single(first);
    }

    private static Enclosure CreateEnclosure() =>
        new("Саванна", "Жаркая саванна",
            new List<Animal> { new("Лев", "Р-р-р!", Gender.Male) });
}
