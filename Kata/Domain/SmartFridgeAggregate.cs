using Kata.Domain.Events;

namespace Kata.Domain;

public class SmartFridgeAggregate
{
    private List<IEvent> _events;
    private List<Item> _itemsInFridge;

    public SmartFridgeAggregate()
    {
        _events = new List<IEvent>();
    }
        
    public void RecordAndApplyDoorWasOpened(string dateTime)
    {
        // Record
        RecordDoorWasOpened(dateTime);
        
        // Apply - Ejemplo con Linq
        ApplyDoorWasOpened();
    }

    private void RecordDoorWasOpened(string dateTime)
    {
        _events.Add(new DoorWasOpened(dateTime));
    }
    
    private void ApplyDoorWasOpened()
    {
        _itemsInFridge.ForEach(item => item.Degradate());
    }
}