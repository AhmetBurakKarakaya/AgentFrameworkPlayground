# Ders 1 — Yönlendirme Dokümanı: İçerik Analiz Kiti

> Bu dosya hazır kod vermiyor; ne yapman gerektiğini, hangi sırayla yapman gerektiğini
> ve takıldığın yerde nereye bakman gerektiğini gösteriyor. Genel çalışma yöntemi ve
> proje konvansiyonları için `../PROJE-BAGLAMI.md`'ye bak. Önce bu klasördeki
> `README.md`'deki "Konu Anlatımı" bölümünü oku (Generative AI, Token/Tokenizasyon,
> Embedding) — kavramları anlamadan koda geçme.

Takıldığında bana (Claude'a) "ders 1, adım X'te takıldım, şunu denedim ama şu hatayı
alıyorum" de — sana ek ipucu veririm, kod yazmam. Bitirdiğinde haber ver, birlikte kısa
bir code review + refactor yapalım.

## Ne İnşa Ediyoruz?

Bir içerik/blog ekibi için üç özellikli bir konsol aracı: (1) taslak bir yazının LLM'e
gönderilmeden önce kaç token tutacağını ve yaklaşık maliyetini hesaplayan bir modül,
(2) taslağı arşivdeki eski yazılarla embedding benzerliğine göre karşılaştırıp en
alakalı olanları bulan bir modül, (3) OpenAI/Azure OpenAI arasında ortam değişkeniyle
geçiş yapabilen, sağlayıcıdan bağımsız bir istemci kurulumu.

## Adım 0 — Proje İskeletini Kur

Rider'da (ya da terminalde) `src/01-GenAiTokenEmbedding/` altında yeni bir konsol
projesi oluştur — adını sen seç (ör. `ContentAnalysisKit` ya da tamamen farklı bir isim,
önemli değil). `src/` altındaki klasör adı, `docs/` altındaki ders klasörüyle aynı
isim olsun (`docs/01-GenAiTokenEmbedding/` ↔ `src/01-GenAiTokenEmbedding/`) — böylece
ders sayısı arttıkça hangi kodun hangi dokümana karşılık geldiği bir bakışta anlaşılır.
`.slnx`'e eklemeyi unutma (Rider yeni proje oluştururken zaten soruyor; komut satırından
gidiyorsan
`dotnet sln AgentFrameworkPlayground.slnx add src/01-GenAiTokenEmbedding/<ProjeAdın>/<ProjeAdın>.csproj`).

Eklemen gereken NuGet paketleri (yaklaşık sürümler — Rider/NuGet sana daha güncel bir
sürüm önerirse onu kullan, sorun değil):

- `Microsoft.Extensions.AI` (~10.8)
- `Microsoft.Extensions.AI.OpenAI` (~10.8)
- `Microsoft.ML.Tokenizers` (~2.0)
- `Microsoft.ML.Tokenizers.Data.O200kBase` (~2.0) — `gpt-4o` ailesinin kullandığı token
  sözlüğünü içerir, `Microsoft.ML.Tokenizers`'ın yanında bu da lazım
- (opsiyonel, sağlayıcı değiştirme kısmı için) `Azure.AI.OpenAI` (~2.1)

**Kabul kriteri:** `dotnet run` (boş bir `Console.WriteLine("merhaba")` ile) hatasız
çalışıyor, paketler restore olmuş durumda.

## Adım 1 — Token ve Maliyet Tahmini (En Kolay, Buradan Başla)

Amaç: verilen bir metnin, verilen bir model için kaç token tuttuğunu ve yaklaşık
maliyetini hesaplayan bir metot/sınıf yaz.

İpuçları:
- `Microsoft.ML.Tokenizers` namespace'inde `TiktokenTokenizer` adında bir sınıf var,
  `CreateForModel(string modelName)` static metoduyla bir model için tokenizer
  oluşturuyorsun. Sonra `EncodeToTokens(text)` ile metni token'lara ayırıp `.Count`
  ile sayabiliyorsun. Genel kalıp (farklı bir örnek üzerinden — bunu doğrudan
  kopyalama, kendi metodunun içine kendi tasarımınla yerleştir):

  ```csharp
  var tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o-mini");
  var tokens = tokenizer.EncodeToTokens("Merhaba dünya, bu bir denemedir.");
  Console.WriteLine(tokens.Count);
  ```

- Maliyet için gerçek bir fiyat API'si yok; kendi küçük bir `Dictionary<string, decimal>`
  ile model adı → "1 milyon token başına USD" eşlemesi tut (rakamları örnek/tahmini
  olarak işaretle, gerçek güncel fiyatı iddia etme).
- Token sayısı × (fiyat / 1_000_000) = tahmini maliyet.

**Kabul kriteri:** En az iki farklı model adıyla (ör. `gpt-4o`, `gpt-4o-mini`) aynı
metni verdiğinde, farklı token sayıları ve farklı maliyet tahminleri konsola basılıyor.
Hiçbir ağ isteği atılmıyor (bu adım tamamen offline çalışmalı).

## Adım 2 — Sağlayıcıdan Bağımsız İstemci Kurulumu

Amaç: ortam değişkenlerine bakıp Azure OpenAI'a (birincil) ya da tanımlıysa doğrudan
OpenAI'a (ikincil/opsiyonel) bağlanan, `IChatClient` ve embedding tarafı için de aynı
mantıkla bir `IEmbeddingGenerator<string, Embedding<float>>` döndüren bir fabrika
(factory) yaz. Ahmet'in aktif Azure OpenAI kaynağı olduğu için birincil yol **Azure
OpenAI** — ama fabrikayı iki sağlayıcıya da açık tasarlamak "sağlayıcıdan
bağımsızlık" fikrini daha iyi gösterir.

İpuçları:
- Azure OpenAI zinciri: `AzureOpenAIClient` sınıfı `Azure.AI.OpenAI` paketinde,
  `new Uri(endpoint)` ve `new ApiKeyCredential(key)` ile kuruluyor; sonrası
  (`GetChatClient(deploymentAdi)` → `AsIChatClient()`) OpenAI'la aynı kalıp. Genel
  kalıp (doğrudan kopyalama, kendi fabrikanın içine kendi tasarımınla yerleştir):

  ```csharp
  var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
  var key = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");
  var azureClient = new AzureOpenAIClient(new Uri(endpoint!), new ApiKeyCredential(key!));
  var chatClient = azureClient.GetChatClient("senin-deployment-adin").AsIChatClient();
  var response = await chatClient.GetResponseAsync("Merhaba, çalışıyor musun?");
  Console.WriteLine(response.Text);
  ```

  **Dikkat:** `GetChatClient(...)`'a verdiğin isim, modelin genel adı (`gpt-4o-mini`)
  değil, Foundry portalında modeli deploy ederken SENİN seçtiğin **deployment adı**
  (ör. `gpt-4o-mini-cheap`). Deploy ederken bu adı not al, kodda onu kullanacaksın.
- API anahtarını **asla** kodun içine yazma. `Environment.GetEnvironmentVariable(...)`
  ile oku; değişken tanımlı değilse anlamlı bir hata fırlatıp programı erken durdur
  (guard clause).
- Embedding tarafı da aynı mantıkla ama `GetEmbeddingClient(embeddingDeploymentAdi)` ve
  `AsIEmbeddingGenerator()` kullanıyor (embedding modeli için de ayrı bir deployment
  açman gerekecek, ör. `text-embedding-3-small`).
- (Opsiyonel/ikincil) Doğrudan OpenAI'a geçiş yolu da fabrikada dursun: `OPENAI_API_KEY`
  tanımlıyken `new OpenAIClient(apiKey).GetChatClient(modelAdi).AsIChatClient()` —
  `AZURE_OPENAI_ENDPOINT` tanımlı değilse ve `OPENAI_API_KEY` tanımlıysa buna düş.

**Kabul kriteri:** `AZURE_OPENAI_ENDPOINT` + `AZURE_OPENAI_API_KEY` tanımlıyken program
Azure OpenAI'a bağlanıp gerçek bir yanıt alıyor; hiçbiri tanımlı değilken program
çökmek yerine anlaşılır bir hata mesajı veriyor.

## Adım 3 — Embedding Tabanlı Benzerlik Arama (En Zor)

Amaç: bir taslak metni, elindeki birkaç örnek "arşiv yazısı" ile karşılaştırıp en
benzer olanları puanlarına göre sıralı şekilde döndüren bir metot yaz.

İpuçları:
- Önce kendi arşivini oluştur: 4-5 tane kısa örnek metin (istediğin konuda, kendi
  seçtiğin bir tema olabilir — illa blog yazısı olmak zorunda değil, sana anlamlı
  gelen herhangi bir küçük metin kümesi).
- Her metni (taslak dahil) `IEmbeddingGenerator.GenerateEmbeddingAsync(text)` ile
  embedding'e çevir; dönen sonucun `.Vector` alanı `ReadOnlyMemory<float>` — asıl
  sayı dizisi orada.
- İki vektör arasındaki **cosine similarity** formülü:

  ```
  cosine_similarity(A, B) = (A · B) / (|A| × |B|)
  ```

  Yani: iki vektörün eleman eleman çarpımlarının toplamı (nokta çarpım / dot product),
  her iki vektörün kendi normlarının (eleman kareleri toplamının karekökü) çarpımına
  bölünür. Bunu bir `for`/`foreach` döngüsüyle kendin yaz — matematiği anlamak burada
  önemli, hazır bir kütüphane fonksiyonu aramana gerek yok.
- Sonuçları puana göre büyükten küçüğe sırala, en yüksek N taneyi döndür.

**Kabul kriteri:** Taslağa konu olarak en yakın arşiv metni en üstte çıkıyor (kendi
arşivinle mantıklı bir sıralama gözlemleyebiliyorsun — ör. "tool calling" hakkında bir
taslak verirsen, "tool calling"le ilgili arşiv metnin en üste gelmeli).

## Adım 4 — Program.cs'te Birleştir

Üç modülü sırayla çağıran, sonuçları okunaklı biçimde konsola basan bir akış yaz.
Sıralama önemli değil ama en azından şunu gösterebilmelisin: aynı taslak için hem token/
maliyet tahminini, hem en benzer arşiv yazılarını, hem de bir sağlayıcı sağlık kontrolü
yanıtını art arda gör.

## Sık Yapılan Hatalar

- API anahtarını `appsettings.json`'a ya da doğrudan koda yazıp yanlışlıkla Git'e
  eklemek. `.gitignore`'da böyle bir dosya varsa bile iki kere kontrol et.
- `TiktokenTokenizer.CreateForModel` çağrısını gerçek OpenAI/Azure modeliyle **karıştırıp**
  chat/embedding çağrılarında kullandığın model adıyla tokenizer'a verdiğin model adının
  aynı "aile"den olmasına dikkat etmemek (ör. `gpt-4o` ailesi `o200k_base` kullanıyor).
- Embedding çağrılarını her seferinde tekrar tekrar (ör. bir döngü içinde arşivi her
  taslak için yeniden embed ederek) yapmak — gerçek bir sistemde arşiv embedding'lerini
  bir kere hesaplayıp saklarsın. Bu derste sorun değil ama fark etmen değerli.

## Takıldığında / Bitirdiğinde

1. Önce hatayı/takıldığın noktayı Claude'a anlat, ek ipucu istersin (kod değil).
2. Bitirdiğinde haber ver; birlikte kısa bir code review yapalım — ders dokümanındaki
   "alıştırma" modundaki gibi: sen anlat, Claude soru sorsun, gerekçeli iyileştirme
   önersin, sonra birlikte refactor edin.
