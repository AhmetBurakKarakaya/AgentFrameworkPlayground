using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace ContentAnalysisKit.Providers;

/// <summary>
/// <see cref="IChatClient"/> ve <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> örneklerini üreten
/// factory. Alttaki <see cref="OpenAIClient"/>'ı bir kez oluşturup saklar (cache), böylece her
/// chat/embedding istemcisi istendiğinde yeniden bağlantı/kimlik doğrulama kurulmaz.
/// <see cref="AzureOpenAiSettings"/> constructor'dan enjekte edilir (dependency injection) — bu, DI
/// container kullanmadan da DI prensibine uymanın bir yolu ve ileriki derslerde (ASP.NET Core, .NET
/// Aspire) göreceğimiz gerçek DI container'lara bir hazırlık.
/// <para>
/// Sağlayıcıya özgü <c>AzureOpenAIClient</c> yerine bilinçli olarak <see cref="OpenAIClient"/>
/// kullanılıyor: Azure, kaynağının önünde OpenAI uyumlu bir <c>/openai/v1/</c> ucu sunduğu için aynı
/// istemci tipi hem Azure'a hem OpenAI'ye hem de OpenAI protokolünü konuşan diğer sağlayıcılara
/// (Ollama, vLLM, Groq…) bağlanabiliyor. Böylece sağlayıcı değişikliği kod değişikliği değil,
/// yalnızca ortam değişkeni değişikliği oluyor.
/// </para>
/// </summary>
public sealed class AiClientFactory
{
    private readonly AzureOpenAiSettings _settings;
    private readonly OpenAIClient _openAiClient;

    /// <summary>
    /// Verilen ayarlarla alttaki <see cref="OpenAIClient"/>'ı bir kez kurar.
    /// </summary>
    /// <param name="settings">Endpoint, API key ve deployment adlarını içeren ayarlar.</param>
    public AiClientFactory(AzureOpenAiSettings settings)
    {
        _settings = settings;
        _openAiClient = new OpenAIClient(
            new ApiKeyCredential(_settings.ApiKey),
            new OpenAIClientOptions { Endpoint = _settings.OpenAiV1Endpoint });
    }

    /// <summary>
    /// Ayarlardaki chat deployment'ına bağlı, <c>Microsoft.Extensions.AI</c> soyutlaması olan
    /// bir <see cref="IChatClient"/> döner. Sağlayıcıya özgü tip yerine bu soyutlamanın
    /// dönmesi, çağıran kodun belirli bir sağlayıcıya (Azure/OpenAI/başka) bağımlı olmamasını sağlar.
    /// </summary>
    public IChatClient CreateChatClient()
        => _openAiClient.GetChatClient(_settings.ChatDeployment).AsIChatClient();

    /// <summary>
    /// Ayarlardaki embedding deployment'ına bağlı, <c>Microsoft.Extensions.AI</c> soyutlaması olan
    /// bir <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> döner. <see cref="CreateChatClient"/>
    /// ile aynı sağlayıcıdan-bağımsızlık gerekçesi geçerli.
    /// </summary>
    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator()
        => _openAiClient.GetEmbeddingClient(_settings.EmbeddingDeployment).AsIEmbeddingGenerator();
}
