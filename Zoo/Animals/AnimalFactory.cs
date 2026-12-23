namespace Zoo.Animals;

internal static class AnimalFactory
{
    internal static Animal CreateAnimal(AnimalType type)
    {
        return AnimalConfigurations.Animals.TryGetValue(type, out var data)
            ? new Animal(data.name, data.sound, RandomGender.GetRandomGender())
            : throw new ArgumentException("Неизвестный тип животного!", nameof(type));
    }
}