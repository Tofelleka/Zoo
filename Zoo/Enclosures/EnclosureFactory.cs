using Zoo.Animals;

namespace Zoo.Enclosures
{
    internal sealed class EnclosureFactory
    {
        private readonly Random _random;
        
        private readonly AnimalFactory _animalFactory;
        
        internal EnclosureFactory(Random random,AnimalFactory animalFactory)
        {
            ArgumentNullException.ThrowIfNull(random, nameof(random));
            ArgumentNullException.ThrowIfNull(animalFactory, nameof(animalFactory));
            
            _animalFactory = animalFactory;
            _random = random;
        }
        
        internal List<Enclosure> CreateEnclosures()
        {
            var enclosures = new List<Enclosure>();
            
            EnclosureType[] types = Enum.GetValues<EnclosureType>();

            foreach (var type in types)
            {
                if (EnclosureConfigurations.Enclosures.TryGetValue(type, out var data))
                {
                    var animals = new List<Animal>();

                    var quantityAnimals = _random.Next(EnclosureConfigurations.MinCapacity,
                        EnclosureConfigurations.MaxCapacity + 1);

                    for (var j = 0; j < quantityAnimals; j++)
                    {
                        animals.Add(_animalFactory.CreateAnimal(data.animalType));
                    }

                    enclosures.Add(new Enclosure(data.name, data.description, animals));
                }
                else
                {
                    throw new ArgumentException("Неизвестный тип вольера!", nameof(type));
                }
            }

            return enclosures;
        }
    }
}