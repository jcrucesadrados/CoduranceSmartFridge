using Kata.Domain;
using Kata.Infrastructure;
using Kata.Infrastructure.Wrappers;

namespace Kata;

public class Facade
{
    protected SmartFridgeAggregate _smartFridge;
    protected IClock _clock;
    protected IController _controller;
    
    
    public Facade()
    {
        _smartFridge = new SmartFridgeAggregate();
        _clock = new SystemClock();
        _controller = new Controller(_clock);
        
        // Here we connect the aggregate with the events as a listener
        _controller.DoorWasOpened += _smartFridge.RecordAndApplyDoorWasOpened;
    }

    public void AddItem(Item item)
    {
        //TODO: Implement this method
    }
}