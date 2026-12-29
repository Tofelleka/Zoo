using Zoo.Enclosures;

namespace Zoo
{
    internal sealed class Zoo
    {
        private readonly EnclosureFactory _enclosureFactory;
        
        private readonly List<Enclosure> _enclosures;

        internal Zoo(Random random, EnclosureFactory enclosureFactory)
        {
            ArgumentNullException.ThrowIfNull(random, nameof(random));
            ArgumentNullException.ThrowIfNull(enclosureFactory, nameof(enclosureFactory));
            
            _enclosureFactory = enclosureFactory;
            _enclosures = _enclosureFactory.CreateEnclosures();
        }

        internal List<Enclosure> GetEnclosures()
        {
            return [.. _enclosures];
        }
    }
}