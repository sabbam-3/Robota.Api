using Microsoft.AspNetCore.Http;

namespace Robota.Shared.Requests;

public class CreateVoiceChatRequest
{
    public IFormFile AudioFile { get; set; }
}