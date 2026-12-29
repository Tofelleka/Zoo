namespace Zoo.Animals;

internal sealed class AnimalFactory
{
    private readonly Gender[] _genders;
    
    internal AnimalFactory(Gender[] genders)
    {
        _genders = genders;
    }
    
    internal Animal CreateAnimal(AnimalType type, Random random)
    {
        return AnimalConfigurations.Animals.TryGetValue(type, out var data)
            ? new Animal(data.name, data.sound, GetRandomGender(random))
            : throw new ArgumentException("Неизвестный тип животного!", nameof(type));
    }
    
    private Gender GetRandomGender(Random random) => _genders[random.Next(_genders.Length)];
}