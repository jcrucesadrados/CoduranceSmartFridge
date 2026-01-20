using Kata.Domain.Events;

namespace Kata.Infrastructure;

public interface IController
{
    public event Delegates.DoorWasOpened? DoorWasOpened;

    public void OpenDoor();
}