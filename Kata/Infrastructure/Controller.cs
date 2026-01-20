using System.Globalization;
using Kata.Domain.Events;
using Kata.Infrastructure.Wrappers;

namespace Kata.Infrastructure;

public class Controller (IClock clock) : IController
{
    public event Delegates.DoorWasOpened? DoorWasOpened;

    public void OpenDoor()
    {
        DoorWasOpened?.Invoke(clock.GetCurrentDateTime().ToString(CultureInfo.InvariantCulture));
    }
}