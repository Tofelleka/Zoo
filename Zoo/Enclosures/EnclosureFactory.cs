using Zoo.Animals;

namespace Zoo.Enclosures
{
    internal sealed class EnclosureFactory
    {
        private readonly AnimalFactory _animalFactory;
        
        internal EnclosureFactory(AnimalFactory animalFactory)
        {
            ArgumentNullException.ThrowIfNull(animalFactory, nameof(animalFactory));
            
            _animalFactory = animalFactory;
        }
        
        internal List<Enclosure> CreateEnclosures(Random random, EnclosureType[] types)
        {
            ArgumentNullException.ThrowIfNull(random, nameof(random));
            
            var enclosures = new List<Enclosure>();

            foreach (var type in types)
            {
                if (EnclosureConfigurations.Enclosures.TryGetValue(type, out var data))
                {
                    var animals = new List<Animal>();

                    var quantityAnimals = random.Next(EnclosureConfigurations.MinCapacity,
                        EnclosureConfigurations.MaxCapacity + 1);

                    for (var j = 0; j < quantityAnimals; j++)
                    {
                        animals.Add(_animalFactory.CreateAnimal(data.animalType, random));
                    }

                    enclosures.Add(new Enclosure(data.name, data.description, animals));
                }
                else
                {
                    throw new ArgumentException("Неизвестный тип вольера!");
                }
            }

            return enclosures;
        }
    }
}