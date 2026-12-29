using Zoo.Animals;

namespace Zoo.Enclosures
{
    internal sealed class Enclosure
    {
        private readonly IReadOnlyList<Animal> _animals;

        internal Enclosure(string name, string description, IReadOnlyList<Animal> animals)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(description);
            ArgumentNullException.ThrowIfNull(animals);

            switch (animals.Count)
            {
                case < EnclosureConfigurations.MinCapacity:
                    throw new ArgumentException("Количество зверей в вольере меньше допустимого!", nameof(animals));

                case > EnclosureConfigurations.MaxCapacity:
                    throw new ArgumentOutOfRangeException(nameof(animals),
                        "Количество животных в списке превышает вместимость вольера!");
            }

            Name = name;
            Description = description;
            _animals = [.. animals];
        }

        internal string Name { get; }
        internal string Description { get; }

        internal IReadOnlyList<Animal> GetAnimals() => new List<Animal>(_animals);

        internal int CountByGender(Gender gender) => _animals.Count(animal => animal.Gender == gender);
    }
}