namespace Zoo.Animals;

internal sealed class Animal
{
    internal Animal(string name, string sound, Gender gender)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(sound);

        Name = name;
        Sound = sound;
        Gender = gender;
    }

    internal string Name { get; }
    internal string Sound { get; }
    internal Gender Gender { get; }
}