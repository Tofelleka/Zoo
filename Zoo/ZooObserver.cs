using Zoo.Animals;
using Zoo.Enclosures;

namespace Zoo
{
    internal class ZooObserver(Zoo zoo)
    {
        private const int ExitCommand = 0;

        private readonly Zoo _zoo = zoo ?? throw new ArgumentNullException(nameof(zoo));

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

                var userInput = GetNumberEnclosure(Utils.ReadNumber());

                if (userInput == ExitCommand)
                {
                    break;
                }

                --userInput;

                if (userInput >= 0 && userInput < enclosures.Count)
                {
                    VisitEnclosure(enclosures[userInput]);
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
                    $"  - {animal.Name} ({Illustrator.GetStringGender(animal)}) издает звук: {animal.Sound}")
                .ToList();

            int males = enclosure.CountByGender(Gender.Male);
            int females = enclosure.CountByGender(Gender.Female);

            Illustrator.ShowEnclosureInfo(enclosure.Name, enclosure.Description, animalLines, males, females);
        }

        private int GetNumberEnclosure(int? number)
        {
            if (number != null)
            {
                return (int)number;
            }
            
            throw new Exception("Не вышло получить число!");
        }
    }
}