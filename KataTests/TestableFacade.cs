using Kata;
using Kata.Domain;
using Kata.Infrastructure;
using Kata.Infrastructure.Wrappers;

namespace KataTests;

public class TestableFacade : Facade
{
    public void SetSmartFridge(SmartFridgeAggregate smartFridgeAggregate)
    {
        _smartFridge = smartFridgeAggregate;
    }
    
    public void SetClock(IClock clock)
    {
        _clock = _clock;
    }
    
    public void _SetController(IController controller)
    {
        _controller = _controller;
    } 
}