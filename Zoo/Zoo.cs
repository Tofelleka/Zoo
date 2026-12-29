using Zoo.Enclosures;

namespace Zoo
{
    internal sealed class Zoo
    {
        private readonly IReadOnlyList<Enclosure> _enclosures;

        internal Zoo(Random random, IReadOnlyList<Enclosure> enclosures)
        {
            ArgumentNullException.ThrowIfNull(random, nameof(random));

            _enclosures = enclosures;
        }

        internal List<Enclosure> GetEnclosures()
        {
            return [.. _enclosures];
        }
    }
}