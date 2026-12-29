using Zoo.Animals;
using Zoo.Enclosures;

namespace Zoo;

public sealed class Creator
{
    private readonly ZooObserver _zooObserver;
    
    internal Creator()
    {
        var random = new Random();
        var animalFactory = new AnimalFactory(Enum.GetValues<Gender>());
        var enclosureFactory = new EnclosureFactory(animalFactory);
        var zoo = new Zoo(random, enclosureFactory.CreateEnclosures(random, Enum.GetValues<EnclosureType>()));
        _zooObserver = new ZooObserver(zoo);
    }

    internal void Run() => _zooObserver.Run();
}