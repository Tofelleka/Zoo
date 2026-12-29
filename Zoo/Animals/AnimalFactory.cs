namespace Zoo.Animals;

internal sealed class AnimalFactory
{
    private readonly Random _random;

    private readonly Gender[] _genders;
    
    internal AnimalFactory(Random random)
    {
        ArgumentNullException.ThrowIfNull(random, nameof(random));
        
        _genders = Enum.GetValues<Gender>();
        _random = random;
    }
    
    internal Animal CreateAnimal(AnimalType type)
    {
        return AnimalConfigurations.Animals.TryGetValue(type, out var data)
            ? new Animal(data.name, data.sound, GetRandomGender())
            : throw new ArgumentException("Неизвестный тип животного!", nameof(type));
    }
    
    private Gender GetRandomGender() => _genders[_random.Next(_genders.Length)];
}