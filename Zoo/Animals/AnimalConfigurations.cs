namespace Zoo.Animals;

internal enum Gender
{
    Female = 0,
    Male = 1
}

internal enum AnimalType
{
    Leon = 0,
    Wolf = 1,
    Drake = 2,
    Crow = 3
}

internal static class AnimalConfigurations
{
    internal static readonly IReadOnlyDictionary<AnimalType, (string name, string sound)> Animals =
        new Dictionary<AnimalType, (string name, string sound)>
        {
            { AnimalType.Leon, ("Лев", "Р-р-р!") },
            { AnimalType.Wolf, ("Волк", "Аууууууфф") },
            { AnimalType.Drake, ("Селезень", "Кря-кря") },
            { AnimalType.Crow, ("Ворона", "Кар-кар") }
        };
}