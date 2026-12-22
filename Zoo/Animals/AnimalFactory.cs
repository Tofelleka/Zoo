namespace Zoo.Animals;

internal static class AnimalFactory
{
    internal static Animal CreateAnimal(AnimalType type)
    {
        var data = AnimalConfigurations.Animals[type];

        return new Animal(data.name, data.sound, RandomGender.GetRandomGender());
    }
}