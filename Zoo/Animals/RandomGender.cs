namespace Zoo.Animals;

internal enum Gender
{
    Female = 0,
    Male = 1
}

internal static class RandomGender
{
    private static readonly Gender[] Genders = Enum.GetValues<Gender>();
    
    internal static Gender GetRandomGender()=> Genders[Random.Shared.Next(Genders.Length)];
}