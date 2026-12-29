using Zoo.Enclosures;

namespace Zoo
{
    internal sealed class Zoo
    {
        private readonly IReadOnlyList<Enclosure> _enclosures;

        internal Zoo(IReadOnlyList<Enclosure> enclosures)
        {
            ArgumentNullException.ThrowIfNull(enclosures, nameof(enclosures));

            if (enclosures.Count == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(enclosures));
            }

            _enclosures = [.. enclosures];
        }

        internal List<Enclosure> GetEnclosures()
        {
            return [.. _enclosures];
        }
    }
}