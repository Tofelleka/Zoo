using Zoo.Enclosures;

namespace Zoo
{
    internal class Zoo
    {
        private readonly List<Enclosure> _enclosures;

        internal Zoo()
        {
            _enclosures = EnclosureFactory.CreateEnclosures();
        }

        internal List<Enclosure> GetEnclosures()
        {
            return [.. _enclosures];
        }
    }
}