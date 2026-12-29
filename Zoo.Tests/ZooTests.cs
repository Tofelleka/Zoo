using Zoo.Animals;
using Zoo.Enclosures;

namespace Zoo.Tests;

public class ZooTests
{
    [Fact]
    public void ListIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new Zoo(null!));
    }

    [Fact]
    public void ListIsEmpty()
    {
        List<Enclosure> enclosures = [];
        
        Assert.Throws<ArgumentOutOfRangeException>(() => new Zoo(enclosures));
    }

    [Fact]
    public void CopyList()
    {
        var random = new Random();
        
        var factory = new EnclosureFactory(random, new AnimalFactory(random));

        var enclosures = factory.CreateEnclosures();
        
        var zoo = new Zoo(enclosures);

        var temp = zoo.GetEnclosures();
        
        temp.Clear();

        Assert.False(zoo.GetEnclosures().Equals(temp));
        Assert.False(zoo.GetEnclosures().Count == temp.Count);
    }
}