using Zoo.Animals;

namespace Zoo.Enclosures;

internal enum EnclosureType
{
    Savannah = 1,
    Forest = 2,
    Pond = 3,
    Suburb = 4
}

internal static class EnclosureConfigurations
{
    public const int MinCapacity = 1;
    public const int MaxCapacity = 10;
    
    public static readonly
        IReadOnlyDictionary<EnclosureType, ( AnimalType animalType, string name, string description)>
        Enclosures = new Dictionary<EnclosureType, ( AnimalType animalType, string name, string description)>
        {
            { EnclosureType.Savannah, (AnimalType.Leon, "Саванна", "Жаркая саванна с хищными кошками.") },
            { EnclosureType.Forest, (AnimalType.Wolf, "Лес", "Густой лес с волками.") },
            { EnclosureType.Pond, (AnimalType.Drake, "Пруд", "Водоём с птицами.") },
            { EnclosureType.Suburb, (AnimalType.Crow, "Пригород", "Пригородный участок с воронами.") }
        };
}