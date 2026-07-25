using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace ActionItemAgent.Providers;

internal sealed class ChatClientFactory(AiProviderSettings settings)
{
    private readonly OpenAIClient _openAiClient = new(
        new ApiKeyCredential(settings.ApiKey),
        new OpenAIClientOptions { Endpoint = settings.Endpoint });

    public IChatClient CreateChatClient()
        => _openAiClient.GetChatClient(settings.ChatModel).AsIChatClient();

}
