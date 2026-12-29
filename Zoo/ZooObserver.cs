using Zoo.Animals;
using Zoo.Enclosures;

namespace Zoo
{
    internal class ZooObserver
    {
        private const int ExitCommand = 0;

        private readonly Zoo _zoo;

        internal ZooObserver(Zoo zoo)
        {
            ArgumentNullException.ThrowIfNull(_zoo);

            _zoo = zoo;
        }

        internal void Run()
        {
            while (true)
            {
                var enclosures = _zoo.GetEnclosures();

                var enclosureLines = enclosures.Select((enclosure, index) => $"  {index + 1} - {enclosure.Name}")
                    .ToList();

                var menuLines = new List<string>
                {
                    $"  {ExitCommand} - Выйти из зоопарка",
                    "",
                    "  Введите номер вольера:"
                };

                Illustrator.ShowMainMenu(enclosureLines, menuLines);

                var userInput = Utils.ReadNumber();

                if (userInput is ExitCommand or null)
                {
                    break;
                }

                --userInput;

                if (userInput >= 0 && userInput < enclosures.Count)
                {
                    VisitEnclosure(enclosures[(int)userInput]);
                }
                else
                {
                    Illustrator.ShowErrorInputText();
                }
            }
        }

        private void VisitEnclosure(Enclosure enclosure)
        {
            var animals = enclosure.GetAnimals();

            var animalLines = animals.Select((animal) =>
                    $"  - {animal.Name} ({Illustrator.GetStringGender(animal.Gender)}) издает звук: {animal.Sound}")
                .ToList();

            var males = enclosure.CountByGender(Gender.Male);
            var females = enclosure.CountByGender(Gender.Female);

            Illustrator.ShowEnclosureInfo(enclosure.Name, enclosure.Description, animalLines, males, females);
        }
    }
}