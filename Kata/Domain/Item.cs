namespace Kata.Domain;

public class Item
{
    private const int HoursToSubtractWhenSealed = -1;
    private const int HoursToSubtractWhenOpen = -5;
    
    public readonly string Name;
    public DateTime ExpiresAt;
    public bool IsSealed;

    public Item(string name, DateTime expiresAt, bool isSealed)
    {
        Name = name;
        ExpiresAt = expiresAt;
        IsSealed = isSealed;
    }

    public void Degradate()
    {
        int timeToSubtract = IsSealed ? HoursToSubtractWhenSealed : HoursToSubtractWhenOpen;
        ExpiresAt = ExpiresAt.AddHours(timeToSubtract);
    }
}