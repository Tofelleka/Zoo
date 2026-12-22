using Zoo.Animals;

namespace Zoo.Enclosures
{
    internal static class EnclosureFactory
    {
        internal static List<Enclosure> CreateEnclosures()
        {
            var enclosures = new List<Enclosure>();

            EnclosureType[] enclosuresType = Enum.GetValues<EnclosureType>();

            foreach (var type in enclosuresType)
            {
                var data = EnclosureConfigurations.Enclosures[type];
                
                var animals = new List<Animal>();

                var quantityAnimals = Utils.GetRandomNumber(EnclosureConfigurations.MinCapacity,
                    EnclosureConfigurations.MaxCapacity + 1);

                for (var j = 0; j < quantityAnimals; j++)
                {
                    animals.Add(AnimalFactory.CreateAnimal(data.animalType));
                }

                enclosures.Add(new Enclosure(data.name, data.description, animals));
            }

            return enclosures;
        }
    }
}