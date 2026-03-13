namespace Robota.Api.Abstractions;

public interface INavigationService
{
    public Task TurnRight(int centimeter);

    public Task TurnLeft(int centimeter);

    public Task MoveForward(int centimeter);

    public Task MoveBackward(int centimeter);
}