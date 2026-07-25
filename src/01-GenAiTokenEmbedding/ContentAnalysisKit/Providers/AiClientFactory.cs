using System.ClientModel;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;

namespace ContentAnalysisKit.Providers;

/// <summary>
/// Azure OpenAI tabanlı <see cref="IChatClient"/> ve <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/>
/// örneklerini üreten factory. Alttaki <see cref="AzureOpenAIClient"/>'ı bir kez oluşturup saklar (cache),
/// böylece her chat/embedding istemcisi istendiğinde yeniden bağlantı/kimlik doğrulama kurulmaz.
/// <see cref="AzureOpenAiSettings"/> constructor'dan enjekte edilir (dependency injection) — bu, DI
/// container kullanmadan da DI prensibine uymanın bir yolu ve ileriki derslerde (ASP.NET Core, .NET
/// Aspire) göreceğimiz gerçek DI container'lara bir hazırlık.
/// </summary>
public sealed class AiClientFactory
{
    private readonly AzureOpenAiSettings _settings;
    private readonly AzureOpenAIClient _azureClient;

    /// <summary>
    /// Verilen ayarlarla alttaki <see cref="AzureOpenAIClient"/>'ı bir kez kurar.
    /// </summary>
    /// <param name="settings">Endpoint, API key ve deployment adlarını içeren ayarlar.</param>
    public AiClientFactory(AzureOpenAiSettings settings)
    {
        _settings = settings;
        _azureClient = new AzureOpenAIClient(_settings.Endpoint, new ApiKeyCredential(_settings.ApiKey));
    }

    /// <summary>
    /// Ayarlardaki chat deployment'ına bağlı, <c>Microsoft.Extensions.AI</c> soyutlaması olan
    /// bir <see cref="IChatClient"/> döner. Sağlayıcıya özgü (Azure) tip yerine bu soyutlamanın
    /// dönmesi, çağıran kodun belirli bir sağlayıcıya (Azure/OpenAI/başka) bağımlı olmamasını sağlar.
    /// </summary>
    public IChatClient CreateChatClient()
        => _azureClient.GetChatClient(_settings.ChatDeployment).AsIChatClient();

    /// <summary>
    /// Ayarlardaki embedding deployment'ına bağlı, <c>Microsoft.Extensions.AI</c> soyutlaması olan
    /// bir <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> döner. <see cref="CreateChatClient"/>
    /// ile aynı sağlayıcıdan-bağımsızlık gerekçesi geçerli.
    /// </summary>
    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator()
        => _azureClient.GetEmbeddingClient(_settings.EmbeddingDeployment).AsIEmbeddingGenerator();
}
