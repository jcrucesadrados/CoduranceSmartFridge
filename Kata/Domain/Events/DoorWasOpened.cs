namespace Kata.Domain.Events;

public record DoorWasOpened(string OpenedAt): IEvent
{

}