using Robota.Api.Abstractions;
using Robota.Shared.Requests;

namespace Robota.Api.Services;

internal sealed class NavigationService(IHttpClientFactory httpClientFactory, ILogger<NavigationService> logger) : INavigationService
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient(nameof(NavigationService));

    public async Task TurnRight(int centimeter)
    {
        NavigationRequest request = new()
        {
            Command = "turn-right",
            Centimeters = centimeter
        };

        var response = await _httpClient.PostAsJsonAsync("turn-right", request);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Failed to turn right. Status code: {StatusCode}", response.StatusCode);
        }
    }

    public async Task TurnLeft(int centimeter)
    {
        NavigationRequest request = new()
        {
            Command = "turn-left",
            Centimeters = centimeter
        };

        var response = await _httpClient.PostAsJsonAsync("turn-left", request);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Failed to turn left. Status code: {StatusCode}", response.StatusCode);
        }
    }

    public async Task MoveForward(int centimeter)
    {
        NavigationRequest request = new()
        {
            Command = "move-forward",
            Centimeters = centimeter
        };

        var response = await _httpClient.PostAsJsonAsync("move-forward", request);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Failed to move forward. Status code: {StatusCode}", response.StatusCode);
        }
    }

    public async Task MoveBackward(int centimeter)
    {
        NavigationRequest request = new()
        {
            Command = "move-backward",
            Centimeters = centimeter
        };

        var response = await _httpClient.PostAsJsonAsync("move-backward", request);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Failed to move backward. Status code: {StatusCode}", response.StatusCode);
        }
    }
}