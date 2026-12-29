using Zoo.Animals;
using Zoo.Enclosures;

namespace Zoo;

public sealed class Creator
{
    private readonly ZooObserver _zooObserver;
    
    internal Creator()
    {
        var random = new Random();
        var animalFactory = new AnimalFactory(random);
        var enclosureFactory = new EnclosureFactory(random,animalFactory);
        var zoo = new Zoo(enclosureFactory.CreateEnclosures());
        _zooObserver = new ZooObserver(zoo);
    }

    internal void Run() => _zooObserver.Run();
}