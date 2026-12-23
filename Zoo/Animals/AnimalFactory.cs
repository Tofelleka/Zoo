namespace Zoo.Animals;

internal static class AnimalFactory
{
    internal static Animal CreateAnimal(AnimalType type, Gender gender)
    {
        return AnimalConfigurations.Animals.TryGetValue(type, out var data)
            ? new Animal(data.name, data.sound, gender)
            : throw new ArgumentException("Неизвестный тип животного!", nameof(type));
    }
}