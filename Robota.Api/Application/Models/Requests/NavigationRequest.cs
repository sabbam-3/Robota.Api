namespace Robota.Api.Application.Models.Requests;

public class NavigationRequest
{
    public string Command { get; set; }

    public int Centimeters { get; set; }
}