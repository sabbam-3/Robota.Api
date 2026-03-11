using Microsoft.AspNetCore.Mvc;
using Robota.Api.Application.Abstractions;
using Robota.Api.Application.Models.Requests;

namespace Robota.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AudioController(
    ISpeechService speechService) : ControllerBase
{
    [HttpPost("synthesize")]
    public async Task<IActionResult> Synthesize([FromBody] SynthesizeRequest request, CancellationToken cancellationToken)
    {
        Stream audioStream = await speechService.SynthesizeAsync(request.Text, cancellationToken);
        return File(audioStream, "audio/wav", "synthesized.wav");
    }

    [HttpPost("transcribe")]
    public async Task<IActionResult> Transcribe([FromForm] TranscribeRequest request, CancellationToken cancellationToken)
    {
        Stream audioStream = request.AudioFile.OpenReadStream();

        string transcription = await speechService.TranscribeAsync(audioStream, cancellationToken);
        
        return Ok(transcription);
    }

    [HttpPost("voice-chat")]
    public async Task<IActionResult> Chat([FromForm] VoiceChatRequest request, CancellationToken cancellationToken)
    {
        Stream transcriptionStream = request.AudioFile.OpenReadStream();
        string transcription = await speechService.TranscribeAsync(transcriptionStream, cancellationToken);

        string response = await speechService.ChatAsync(transcription, cancellationToken);

        Stream speechStream = await speechService.SynthesizeAsync(response, cancellationToken);
        return File(speechStream, "audio/wav", "synthesized.wav");
    }

    [HttpPost("text-to-voice-chat")]
    public async Task<IActionResult> TextToVoiceChat([FromBody] TextToVoiceChatRequest request, CancellationToken cancellationToken)
    {
        string response = await speechService.ChatAsync(request.Text, cancellationToken);
        Stream speechStream = await speechService.SynthesizeAsync(response, cancellationToken);
        return File(speechStream, "audio/wav", "synthesized.wav");
    }
}