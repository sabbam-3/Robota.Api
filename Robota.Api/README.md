# 🤖 Robota.Api

A .NET 8 Web API that powers an AI-driven robot with **voice interaction** and **physical navigation** capabilities. The API integrates with **Azure AI** services (deployed via [ai.azure.com](https://ai.azure.com)) for speech-to-text, text-to-speech, and chat completions, and communicates with an **ESP32** microcontroller for robot movement.

---

## 📋 Table of Contents

- [Features](#-features)
- [Architecture](#-architecture)
- [Prerequisites](#-prerequisites)
- [Azure AI Setup](#-azure-ai-setup)
- [Configuration](#-configuration)
- [Getting Started](#-getting-started)
- [API Endpoints](#-api-endpoints)
- [Project Structure](#-project-structure)
- [How It Works](#-how-it-works)

---

## ✨ Features

| Feature | Description |
|---|---|
| **Text-to-Speech** | Convert text to spoken audio using Azure Cognitive Services (Georgian voice `ka-GE-EkaNeural`) |
| **Speech-to-Text** | Transcribe audio files to text using Azure OpenAI Whisper model |
| **AI Chat** | Chat with GPT-4o-mini via Azure OpenAI with tool-calling support |
| **Voice Chat** | Full voice-in → AI response → voice-out pipeline in a single request |
| **Robot Navigation** | AI agent can autonomously call navigation tools (move forward/backward, turn left/right) on an ESP32-based robot |
| **Swagger UI** | Built-in API documentation and testing interface |

---

## 🏗 Architecture

```
┌──────────────┐     HTTP      ┌──────────────┐     Azure AI     ┌──────────────────┐
│              │  ──────────►  │              │  ─────────────►  │  ai.azure.com    │
│   Client     │               │  Robota.Api  │                  │  - Whisper (STT)  │
│  (Browser /  │  ◄──────────  │  (.NET 8)    │  ◄─────────────  │  - TTS            │
│   Mobile)    │   audio/text  │              │   responses      │  - GPT-4o-mini    │
└──────────────┘               └──────┬───────┘                  └──────────────────┘
                                      │
                                      │ HTTP (tool calls)
                                      ▼
                               ┌──────────────┐
                               │    ESP32      │
                               │  Robot MCU    │
                               └──────────────┘
```

---

## 📦 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- An **Azure account** with access to [Azure AI Foundry (ai.azure.com)](https://ai.azure.com)
- (Optional) An ESP32-based robot accessible over your network

---

## ☁ Azure AI Setup

All AI models are deployed and managed through [ai.azure.com](https://ai.azure.com) (Azure AI Foundry).

### 1. Create an Azure AI Hub & Project

1. Go to [ai.azure.com](https://ai.azure.com) and sign in.
2. Create a new **Hub** (or use an existing one).
3. Inside the hub, create a new **Project**.

### 2. Deploy the Required Models

You need to deploy **3 models/services** from the Azure AI Foundry portal:

#### a) Chat Completions — `gpt-4o-mini`

1. In your project, go to **Model catalog** → search for **gpt-4o-mini**.
2. Click **Deploy** → choose a deployment name.
3. Note the **Endpoint URL** and **API Key** from the deployment details.

#### b) Speech-to-Text — `whisper`

1. In your project, go to **Model catalog** → search for **Whisper**.
2. Click **Deploy** → choose a deployment name (e.g., `whisper`).
3. Note the **Endpoint URL** — the API key is shared with your project.

#### c) Text-to-Speech (Azure Cognitive Services)

1. In the [Azure Portal](https://portal.azure.com), create a **Speech** resource (Cognitive Services).
2. Note the **Endpoint** and **Key** from the resource's Keys & Endpoint page.
3. The voice name used is `ka-GE-EkaNeural` (Georgian). You can change this in configuration.

### 3. Collect Your Credentials

After deploying, you should have:

| Setting | Example |
|---|---|
| **API Key** | `xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` |
| **Chat Endpoint** | `https://<your-resource>.openai.azure.com/` |
| **Chat Model Name** | `gpt-4o-mini` |
| **Whisper Endpoint** | `https://<your-resource>.openai.azure.com/` |
| **Whisper Model Name** | `whisper` |
| **TTS Endpoint** | `https://<your-region>.api.cognitive.microsoft.com/` |
| **TTS Voice Name** | `ka-GE-EkaNeural` |

---

## ⚙ Configuration

### Option A: `appsettings.json` (for development reference)

The configuration schema in `appsettings.json`:

```json
{
  "AzureOpenAI": {
    "ApiKey": "<your-azure-openai-api-key>",
    "TextToSpeech": {
      "Endpoint": "<your-tts-endpoint>",
      "VoiceName": "ka-GE-EkaNeural"
    },
    "SpeechToText": {
      "Endpoint": "<your-whisper-endpoint>",
      "ModelName": "whisper"
    },
    "ChatCompletition": {
      "Endpoint": "<your-chat-endpoint>",
      "ModelName": "gpt-4o-mini",
      "Version": "2024-07-18"
    }
  },
  "ESP32": {
    "Uri": "http://<your-esp32-ip-address>"
  }
}
```

### Option B: User Secrets (recommended for local development)

Since the project has User Secrets enabled, you can store sensitive values securely:

```bash
cd Robota.Api
dotnet user-secrets set "AzureOpenAI:ApiKey" "<your-api-key>"
dotnet user-secrets set "AzureOpenAI:TextToSpeech:Endpoint" "<your-tts-endpoint>"
dotnet user-secrets set "AzureOpenAI:SpeechToText:Endpoint" "<your-whisper-endpoint>"
dotnet user-secrets set "AzureOpenAI:ChatCompletition:Endpoint" "<your-chat-endpoint>"
dotnet user-secrets set "ESP32:Uri" "http://<your-esp32-ip>"
```

### Available Voice Names

The default voice is `ka-GE-EkaNeural` (Georgian). To use a different language/voice, update the `VoiceName` setting. See the [full list of Azure TTS voices](https://learn.microsoft.com/en-us/azure/ai-services/speech-service/language-support?tabs=tts).

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd Robota/Robota.Api
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure your secrets

Set up your Azure credentials using one of the [configuration options](#-configuration) above.

### 4. Run the application

```bash
dotnet run
```

The API will start on:
- **HTTP:** `http://localhost:5017`
- **HTTPS:** `https://localhost:7048`

### 5. Open Swagger UI

Navigate to [http://localhost:5017/swagger](http://localhost:5017/swagger) to explore and test the API endpoints.

---

## 📡 API Endpoints

All endpoints are under `POST /api/audio/`.

### `POST /api/audio/synthesize`

Converts text to speech audio.

- **Content-Type:** `application/json`
- **Request Body:**
  ```json
  {
    "text": "Hello, how are you?"
  }
  ```
- **Response:** `audio/wav` file (`synthesized.wav`)

**cURL Example:**
```bash
curl -X POST http://localhost:5017/api/audio/synthesize \
  -H "Content-Type: application/json" \
  -d '{"text": "გამარჯობა, როგორ ხარ?"}' \
  --output synthesized.wav
```

---

### `POST /api/audio/transcribe`

Transcribes an audio file to text using Whisper.

- **Content-Type:** `multipart/form-data`
- **Form Field:** `audioFile` — a `.wav` audio file
- **Response:** Plain text transcription

**cURL Example:**
```bash
curl -X POST http://localhost:5017/api/audio/transcribe \
  -F "audioFile=@recording.wav"
```

---

### `POST /api/audio/voice-chat`

Full voice chat pipeline: transcribes audio → sends text to AI → returns spoken AI response.

- **Content-Type:** `multipart/form-data`
- **Form Field:** `audioFile` — a `.wav` audio file
- **Response:** `audio/wav` file with the AI's spoken response

**cURL Example:**
```bash
curl -X POST http://localhost:5017/api/audio/voice-chat \
  -F "audioFile=@question.wav" \
  --output response.wav
```

---

### `POST /api/audio/text-to-voice-chat`

Sends text to the AI and returns the response as speech audio.

- **Content-Type:** `application/json`
- **Request Body:**
  ```json
  {
    "text": "Tell me a joke"
  }
  ```
- **Response:** `audio/wav` file with the AI's spoken response

**cURL Example:**
```bash
curl -X POST http://localhost:5017/api/audio/text-to-voice-chat \
  -H "Content-Type: application/json" \
  -d '{"text": "Tell me a joke"}' \
  --output response.wav
```

---

## 📂 Project Structure

```
Robota.Api/
├── Program.cs                          # Application entry point
├── Robota.Api.csproj                   # Project file & NuGet dependencies
├── appsettings.json                    # Configuration schema
│
├── Application/                        # Application layer
│   ├── Abstractions/
│   │   └── ISpeechService.cs           # Speech service interface
│   ├── Models/
│   │   └── Requests/                   # API request DTOs
│   │       ├── SynthesizeRequest.cs
│   │       ├── TranscribeRequest.cs
│   │       ├── VoiceChatRequest.cs
│   │       ├── TextToVoiceChatRequest.cs
│   │       └── NavigationRequest.cs
│   └── Tools/
│       └── NavigationService.cs        # AI-callable navigation tools (ESP32)
│
├── Common/
│   └── Configurations/                 # Strongly-typed config classes
│       ├── AzureOpenAIConfiguration.cs
│       ├── ChatCompletitionConfiguration.cs
│       ├── Esp32Configuration.cs
│       ├── SpeechToTextConfiguration.cs
│       └── TextToSpeechConfiguration.cs
│
├── Controllers/
│   └── AudioController.cs             # REST API endpoints
│
├── Infrastructure/
│   ├── DependencyInjection.cs          # Service registration & DI setup
│   └── Services/
│       └── SpeechService.cs            # Speech service implementation
│
└── Properties/
    └── launchSettings.json             # Launch profiles
```

---

## 🔧 How It Works

### Voice Chat Pipeline

```
Audio Input → Whisper (STT) → GPT-4o-mini (AI Chat) → Azure TTS → Audio Output
```

1. **Transcribe** — Audio is sent to Azure OpenAI's Whisper model to get text.
2. **Chat** — The transcribed text is sent to GPT-4o-mini as a user message.
3. **Tool Calling** — The AI agent can autonomously invoke robot navigation tools (move forward, backward, turn left/right) via the `NavigationService` if the conversation requires physical actions.
4. **Synthesize** — The AI's text response is converted to speech audio via Azure Cognitive Services TTS.

### Robot Navigation (AI Tool Calling)

The `NavigationService` is registered as an **AI tool** that GPT-4o-mini can call automatically. When a user says something like *"move forward 50 centimeters"*, the AI will:

1. Understand the intent.
2. Call the `MoveForward(50)` tool.
3. The tool sends an HTTP command to the ESP32 robot.
4. The AI responds verbally confirming the action.

Available navigation commands:
- `MoveForward(centimeters)`
- `MoveBackward(centimeters)`
- `TurnLeft(centimeters)`
- `TurnRight(centimeters)`

---

## 📦 NuGet Packages

| Package | Version | Purpose |
|---|---|---|
| `Azure.AI.OpenAI` | 2.8.0-beta.1 | Azure OpenAI client (Whisper, GPT) |
| `Microsoft.Agents.AI.OpenAI` | 1.0.0-rc3 | AI Agent with tool-calling support |
| `Microsoft.CognitiveServices.Speech` | 1.48.2 | Azure Speech Services (TTS) |
| `Microsoft.Extensions.AI` | 10.3.0 | AI abstractions & function factory |
| `Swashbuckle.AspNetCore` | 6.6.2 | Swagger / OpenAPI documentation |

---

## 📝 License

This project is for educational and personal use.
