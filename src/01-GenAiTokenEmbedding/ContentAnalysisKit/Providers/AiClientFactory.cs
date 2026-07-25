using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace ContentAnalysisKit.Providers;

/// <summary>
/// <see cref="IChatClient"/> ve <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> örneklerini üreten
/// factory. Alttaki <see cref="OpenAIClient"/>'ı bir kez oluşturup saklar (cache), böylece her
/// chat/embedding istemcisi istendiğinde yeniden bağlantı/kimlik doğrulama kurulmaz.
/// <see cref="AiProviderSettings"/> constructor'dan enjekte edilir (dependency injection) — bu, DI
/// container kullanmadan da DI prensibine uymanın bir yolu ve ileriki derslerde (ASP.NET Core, .NET
/// Aspire) göreceğimiz gerçek DI container'lara bir hazırlık.
/// <para>
/// Sağlayıcıya özgü bir istemci (ör. <c>AzureOpenAIClient</c>) yerine bilinçli olarak
/// <see cref="OpenAIClient"/> kullanılıyor: OpenAI'nin HTTP protokolü fiilî standart hâline geldiği
/// ve Azure dahil pek çok sağlayıcı bu protokolü konuştuğu için, adres ve anahtar dışarıdan
/// verildiğinde aynı istemci tipi hepsine bağlanabiliyor. Sağlayıcının kim olduğu bilgisi bu sınıfta
/// hiç geçmez; yalnızca <see cref="AiProviderSettings.Endpoint"/>'in değerinde durur.
/// </para>
/// </summary>
public sealed class AiClientFactory
{
    private readonly AiProviderSettings _settings;
    private readonly OpenAIClient _openAiClient;

    /// <summary>
    /// Verilen ayarlarla alttaki <see cref="OpenAIClient"/>'ı bir kez kurar.
    /// </summary>
    /// <param name="settings">Endpoint, API key ve model adlarını içeren ayarlar.</param>
    public AiClientFactory(AiProviderSettings settings)
    {
        _settings = settings;
        _openAiClient = new OpenAIClient(
            new ApiKeyCredential(_settings.ApiKey),
            new OpenAIClientOptions { Endpoint = _settings.Endpoint });
    }

    /// <summary>
    /// Ayarlardaki chat modeline bağlı, <c>Microsoft.Extensions.AI</c> soyutlaması olan
    /// bir <see cref="IChatClient"/> döner. Sağlayıcıya özgü tip yerine bu soyutlamanın
    /// dönmesi, çağıran kodun belirli bir sağlayıcıya bağımlı olmamasını sağlar.
    /// </summary>
    public IChatClient CreateChatClient()
        => _openAiClient.GetChatClient(_settings.ChatModel).AsIChatClient();

    /// <summary>
    /// Ayarlardaki embedding modeline bağlı, <c>Microsoft.Extensions.AI</c> soyutlaması olan
    /// bir <see cref="IEmbeddingGenerator{TInput,TEmbedding}"/> döner. <see cref="CreateChatClient"/>
    /// ile aynı sağlayıcıdan-bağımsızlık gerekçesi geçerli.
    /// </summary>
    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator()
        => _openAiClient.GetEmbeddingClient(_settings.EmbeddingModel).AsIEmbeddingGenerator();
}
