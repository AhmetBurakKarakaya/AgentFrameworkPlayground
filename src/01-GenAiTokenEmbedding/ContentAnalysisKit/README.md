# ContentAnalysisKit

Ders 1 (`01-GenAiTokenEmbedding`) kapsamında geliştirilen konsol uygulaması. Amaç, Generative AI ile
çalışırken temel oluşturan üç kavramı — **token/maliyet hesabı**, **provider-agnostic AI istemcisi**
ve **embedding tabanlı benzerlik araması** — gerçek LLM çağrılarıyla uçtan uca deneyimlemek.

Ders dokümanları (konsept anlatımı ve adım adım gereksinimler) için: [`docs/01-GenAiTokenEmbedding/`](../../../docs/01-GenAiTokenEmbedding).
Bu README, o dokümanlardan farklı olarak **sonuçta ne inşa edildiğini** anlatır.

## İçindekiler

- [Ne yapıldı](#ne-yapıldı)
- [Mimari ve klasör yapısı](#mimari-ve-klasör-yapısı)
- [Modül 1 — TokenCost](#modül-1--tokencost)
- [Modül 2 — Providers](#modül-2--providers)
- [Modül 3 — Similarity](#modül-3--similarity)
- [Program.cs — demo akışı](#programcs--demo-akışı)
- [Önemli tasarım kararları ve neden](#önemli-tasarım-kararları-ve-neden)
- [Çalıştırma](#çalıştırma)

## Ne yapıldı

Üç bağımsız ama birbiriyle konuşabilen modülden oluşan bir konsol uygulaması:

1. **TokenCost** — Bir metnin belirli bir model için kaç token'a denk geldiğini ve bunun tahmini USD
   maliyetini hesaplar. Tamamen lokal çalışır, ağ çağrısı gerektirmez.
2. **Providers** — AI sağlayıcısına bağlanmak için gereken ayarları (endpoint, API key, model
   isimleri) toplar ve `Microsoft.Extensions.AI` soyutlamalarına (`IChatClient`,
   `IEmbeddingGenerator<,>`) uyan istemciler üretir.
3. **Similarity** — Bir taslak metni önceden embed edilmiş bir arşivle karşılaştırıp cosine
   similarity'ye göre en alakalı içerikleri bulur.

`Program.cs`, bu üç modülü sırayla çalıştıran dört demo içerir (token/maliyet, chat, embedding,
similarity search) ve gerçek bir sağlayıcıya (Azure AI Foundry kaynağı) karşı test edilmiştir.

## Mimari ve klasör yapısı

```
ContentAnalysisKit/
├── Program.cs                          # Demo giriş noktası, tüm modülleri birbirine bağlar
├── TokenCost/
│   ├── TokenCounter.cs                 # Token sayımı (Microsoft.ML.Tokenizers)
│   └── CostEstimator.cs                # Token → USD maliyet hesabı
├── Providers/
│   ├── AiProviderSettings.cs           # EnvVarNames, AiModels, AiProviderSettings
│   └── AiClientFactory.cs              # IChatClient / IEmbeddingGenerator üretimi
└── Similarity/
    ├── Entity.cs                       # ArchiveEntry, SimilarityResult record'ları
    ├── CosineSimilarity.cs             # Cosine similarity formülü
    └── ArchiveSimilaritySearch.cs      # Arşiv embed etme + en benzer sonuçları bulma
```

Klasörleme, projenin genel konvansiyonuna uyar: her modül kendi klasöründe, tek sorumluluğu olan
sınıflara bölünmüş halde durur (bkz. [SOLID / SRP kararı](#önemli-tasarım-kararları-ve-neden)).

## Modül 1 — TokenCost

| Sınıf | Sorumluluk |
|---|---|
| `TokenCounter` | `Microsoft.ML.Tokenizers` üzerinden, model adına göre doğru tokenizer'ı (ör. `o200k_base`) seçip metnin token sayısını döner. |
| `CostEstimator` | Sabit bir `Dictionary<string, decimal>` fiyat tablosundan (`PricePerMillionTokensUsd`), token sayısı × milyon-token-fiyatı formülüyle tahmini USD maliyeti hesaplar. |

İkisi de **static** sınıf: durum tutmuyorlar (stateless), her çağrı girdiden bağımsız aynı sonucu
üretiyor — bu yüzden instance oluşturmanın (ve DI ile enjekte etmenin) bir faydası yok.

## Modül 2 — Providers

| Sınıf | Sorumluluk |
|---|---|
| `EnvVarNames` | Ortam değişkeni isimlerini (`AI_ENDPOINT`, `AI_API_KEY`) sabitler. |
| `AiModels` | Model/deployment isimlerini (`Chat`, `Embedding`) sabitler. |
| `AiProviderSettings` | Yukarıdaki ikisini birleştirip `FromEnvironment()` ile doğrulanmış, kullanıma hazır bir ayar nesnesi üretir. |
| `AiClientFactory` | `AiProviderSettings`'i constructor'dan alır, alttaki `OpenAIClient`'ı bir kez kurar; `CreateChatClient()` ve `CreateEmbeddingGenerator()` ile `Microsoft.Extensions.AI` soyutlamalarını (`IChatClient`, `IEmbeddingGenerator<string, Embedding<float>>`) döner. |

`AiClientFactory`, kendisine enjekte edilen `AiProviderSettings` dışında hiçbir global/statik
duruma bağımlı değil — bu, DI container olmadan da constructor injection prensibiyle çalışmanın bir
örneği (ileriki derslerde ASP.NET Core / .NET Aspire ile gerçek bir DI container'a geçilecek).

## Modül 3 — Similarity

| Tip | Sorumluluk |
|---|---|
| `ArchiveEntry` (record) | Bir arşiv metnini ve önceden hesaplanmış embedding'ini bir arada tutar. |
| `SimilarityResult` (record) | Bir arama sonucunu (metin + skor) temsil eder. |
| `CosineSimilarity` | `Calculate(a, b)` ile iki embedding vektörü arasındaki cosine similarity skorunu (`dot(a,b) / (‖a‖·‖b‖)`) hesaplar. |
| `ArchiveSimilaritySearch` | `EmbedArchiveAsync(texts)` ile bir metin listesini tek bir batch çağrısıyla embed eder; `FindMostSimilarAsync(draftText, archive, topN)` ile taslak metni embed edip arşivdeki her kayıtla karşılaştırır, en yüksek skorlu `topN` sonucu döner. |

`ArchiveSimilaritySearch`, `IEmbeddingGenerator<string, Embedding<float>>` soyutlamasına bağımlı
(constructor injection) — sağlayıcıya özgü somut bir tipe değil. Bu sayede sağlayıcı değişse (ör.
OpenAI'a, ya da yerel bir modele) bu sınıfın hiçbir satırı değişmez.

## Program.cs — demo akışı

`Program.cs`, ayarları ve factory'i **bir kez** kurar, sonra sırasıyla dört local function'ı
çalıştırır:

1. `RunTokenCostDemo()` — gpt-4o ve gpt-4o-mini için aynı örnek metnin token sayısını ve maliyetini
   karşılaştırır. (Not: iki model de aynı tokenizer ailesini — `o200k_base` — kullandığı için token
   sayıları eşit çıkar; farklılaşan tek şey milyon-token-başına fiyattır.)
2. `RunChatDemo(factory)` — yapılandırılmış chat modeline bir mesaj gönderip yanıtı yazdırır.
3. `RunEmbeddingDemo(factory)` — bir örnek metni embed edip vektör boyutunu (1536,
   `text-embedding-3-small` için beklenen değer) doğrular.
4. `RunSimilarityDemo(factory)` — dört farklı konuda (uzaktan çalışma, AI/agent, kahve, hibrit
   çalışma) sabit bir arşivi embed eder, konusu arşivdeki iki metne yakın bir taslakla karşılaştırır
   ve en alakalı 3 sonucu skorlarıyla listeler. Gerçek çalıştırmada alakasız içerik (kahve demleme)
   en düşük skoru alarak beklenen davranışı doğrulamıştır.

Demo fonksiyonları `static local function` olarak `#region Helpers` altında tutuluyor — ayrı
sınıflara bölünmediler çünkü her biri tek bir demo akışını temsil eden, birbirinden bağımsız,
tekrar kullanılmayan kod parçaları (YAGNI: henüz ihtiyaç olmayan bir soyutlama eklenmedi).

## Önemli tasarım kararları ve neden

- **`static` vs `sealed class`**: Durum tutmayan, saf fonksiyon gibi davranan yardımcılar (`TokenCounter`,
  `CostEstimator`, `CosineSimilarity`) `static` sınıf; constructor injection ile bağımlılık alan
  servisler (`AiClientFactory`, `ArchiveSimilaritySearch`) `sealed class` olarak tasarlandı.
- **SRP (Single Responsibility Principle)**: "Tek metotlu sınıf" değil, "değişme nedeni tek olan
  sınıf" olarak yorumlandı. Bu yüzden `TokenCounter`/`CostEstimator` ayrı sınıflara bölündü (token
  sayma mantığı ile fiyatlandırma mantığı farklı nedenlerle değişebilir), ama `AiClientFactory`'nin
  iki metodu (`CreateChatClient`/`CreateEmbeddingGenerator`) tek sınıfta kaldı çünkü ikisi de aynı
  nedenle değişir: AI istemcisinin kurulum detayları.
- **Env var vs. const ayrımı**: `AI_ENDPOINT` ve `AI_API_KEY` gibi ortama göre
  değişen, gizli (secret) değerler environment variable olarak okunuyor; `gpt-5-mini` gibi projeye
  özgü, ortamdan bağımsız model isimleri ise const olarak sabitlendi. Her ortam değişkenine
  ihtiyaç yok — sadece gerçekten ortama göre değişenler env'den okunuyor.
- **`Microsoft.Extensions.Configuration` yerine `Environment.GetEnvironmentVariable`**: appsettings.json
  tabanlı katmanlı konfigürasyon modeli bilinçli olarak bu derse eklenmedi; bu konu ileriki derslerde
  (ASP.NET Core / .NET Aspire, Ders 3–4) ele alınacak. Şu an için basit env var okuma yeterli ve
  erken soyutlama (premature abstraction) yaratmıyor.
- **`InvalidOperationException` vs `ArgumentException`**: `RequireEnv` içinde eksik bir ortam
  değişkeni `InvalidOperationException` fırlatıyor çünkü sorun çağıranın verdiği bir parametreden
  değil, dış ortamın (environment) yanlış yapılandırılmış olmasından kaynaklanıyor.
  `CostEstimator.EstimateCost` ve `CosineSimilarity.Calculate` ise `ArgumentException` fırlatıyor
  çünkü sorun doğrudan çağıranın geçirdiği parametrede (bilinmeyen model adı, uyumsuz vektör boyutu).
- **Decimal literal (`4.00m`) vs. `(decimal)4.00` cast**: Fiyat tablosunda `double` literal'i
  `decimal`'e cast etmek yerine doğrudan `m` suffix'li decimal literal kullanıldı — double→decimal
  cast'i ondalık sayılarda hassasiyet (precision) kaybına yol açabilir; `m` suffix'i sayının baştan
  decimal olarak temsil edilmesini garanti eder.
- **`ReadOnlySpan<float>` vs `ReadOnlyMemory<float>`**: `CosineSimilarity.Dot`, private/kısa
  ömürlü/senkron bir yardımcı olduğu için `Span` alıyor (stack-only, kopyalamasız, en hızlı seçenek).
  Dışa açık `Calculate` metodu ise `Memory` alıyor çünkü çağıran taraf (`Embedding<float>.Vector`)
  veriyi `Memory` olarak veriyor; `Memory`, `Span`'ın aksine heap'te saklanabilir ve `async` sınırları
  arasında taşınabilir — `.Span` ile metot içinde `Span`'a çevrilip kullanılıyor.
- **Batch embedding çağrısı**: `EmbedArchiveAsync`, arşivdeki her metin için ayrı ayrı
  `GenerateAsync` çağırmak yerine tüm listeyi tek bir `GenerateAsync(IEnumerable<string>)`
  çağrısında gönderiyor — gereksiz ağ round-trip'lerini önlüyor.
- **Provider-agnostic soyutlamalar**: `AiClientFactory` ve `ArchiveSimilaritySearch`, sağlayıcıya
  özgü somut tipleri değil `Microsoft.Extensions.AI`'ın `IChatClient`/`IEmbeddingGenerator<,>`
  soyutlamalarını kullanıyor — sağlayıcı (Azure/OpenAI/başka) değişse bile tüketen kod değişmeden
  kalabilir.
- **Sağlayıcıya özgü istemci yerine `OpenAIClient`**: Bağlantı katmanında `Azure.AI.OpenAI` +
  `AzureOpenAIClient` yerine, OpenAI protokolünü konuşan `OpenAI` paketi ve `OpenAIClient`
  kullanılıyor. OpenAI'nin HTTP protokolü fiilî standart hâline geldiği için — Azure kaynağının
  önünde OpenAI uyumlu bir `/openai/v1/` ucu var, Ollama/vLLM/Groq da aynı protokolü konuşuyor —
  adres ve anahtar dışarıdan verildiğinde tek bir istemci tipi hepsine yetiyor. Soyutlama zaten
  `IChatClient` seviyesinde vardı; bu değişiklik **bağımlılığın hangi noktadan kurulduğunu**
  iyileştiriyor. Kimlik doğrulama API key ile (`ApiKeyCredential`) yapılıyor; keyless (Microsoft
  Entra ID) geçişi bilinçli olarak Ders 4'e bırakıldı.
- **İsimlendirmede sağlayıcı adı geçmemesi**: Tipler `AzureOpenAiSettings`/`AzureOpenAiDeployments`
  değil, `AiProviderSettings`/`AiModels`; ortam değişkenleri `AZURE_OPENAI_*` değil, `AI_ENDPOINT`
  ve `AI_API_KEY`. Gerekçe: bağlantı katmanını sağlayıcıdan bağımsız hâle getirip isimleri Azure'a
  çivili bırakmak, sağlayıcı değiştirme maliyetini koddan isimlere kaydırmak olurdu — sağlayıcı
  değişince kod çalışır ama her isim yalan söylemeye başlardı. **Hangi sağlayıcıya bağlanıldığı
  bilgisi artık yalnızca ortam değişkenlerinin değerinde duruyor.**
- **Endpoint'in tam adres olarak saklanması**: `AI_ENDPOINT`, kökü değil istemcinin doğrudan
  kullanabileceği tam adresi tutar (Azure için `.../openai/v1/`, Ollama için
  `http://localhost:11434/v1/`). Yol ekleme mantığı kodda tutulsaydı bu, sağlayıcıya özgü bir
  bilginin koda sızması olurdu. `FromEnvironment` yalnızca sondaki `/` karakterini normalize eder.

## Çalıştırma

Aşağıdaki ortam değişkenlerinin tanımlı olması gerekir:

```
AI_ENDPOINT=<sağlayıcının OpenAI uyumlu taban adresi>
AI_API_KEY=<api anahtarı>
```

Azure AI Foundry kaynağı için `AI_ENDPOINT`, kaynağın kökü değil OpenAI uyumlu ucu olmalıdır:
`https://<kaynak-adi>.services.ai.azure.com/openai/v1/`. Kurulum adımları için
[`docs/AZURE-KURULUM.md`](../../../docs/AZURE-KURULUM.md).

Ardından proje klasöründe:

```
dotnet run
```

`Program.cs` içindeki demo çağrılarından istenmeyenler yorum satırına alınarak (veya geri
açılarak) hangi modülün test edileceği seçilebilir.
