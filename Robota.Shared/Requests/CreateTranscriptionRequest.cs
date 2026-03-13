using Microsoft.AspNetCore.Http;

namespace Robota.Shared.Requests;

public class CreateTranscriptionRequest
{
    public IFormFile AudioFile { get; set; }
}