# Proje Bağlamı (Claude için de, Ahmet için de)

> Bu dosya, bu solution'a **farklı bir sohbette/oturumda** dönüldüğünde hızla bağlam
> kazanmak için var. Yeni bir sohbette bu projeye devam edilecekse: önce bu dosyayı,
> sonra `README.md`'deki durum tablosunu, sonra (ilgili dersteyse) o dersin
> `README.md` + `REQUIRED.md`'sini oku. Kod yazmadan önce Ahmet'e "kaldığın yer neresi,
> ne denedin" diye sor — dosyalardaki durum bilgisi güncel olmayabilir.

## Bu Proje Ne, Neden Var?

Ahmet, "Microsoft Agent Framework in Practice (.NET)" isimli bir kurs izliyor
(kayıtlar + ders dokümanları `../../dersler/` altında — bu dosyanın bulunduğu `docs/`
klasörünün İKİ üst dizinindeki `dersler/` klasörü). Bu solution, o kursta işlenen
konuları **kursun kendi mini projelerini kopyalamadan**, farklı ve gerçek hayattan
senaryolarla uygulayarak öğrenmeyi pekiştirmek için kuruldu.

## Çalışma Yöntemi — ÇOK ÖNEMLİ, DEĞİŞTİRİLMEDEN UYULACAK

> **2026-07 güncellemesi:** Aşağıdaki yöntem Ders 2'nin başında revize edildi. Eski hâli
> (ders başına ayrı `README.md`/`REQUIRED.md` dokümanı + "Claude kesinlikle kod yazmaz")
> Ders 1'de kullanıldı ama Ahmet canlı, checkpoint checkpoint mentorluğa geçmek istedi —
> aşağıdaki güncel kurallar geçerli olan.

**Varsayılan olarak Ahmet kodu kendisi yazar; Claude örneklerle anlatır.** Ahmet henüz
kod yazmayı öğrenen biri olduğu için Claude her checkpoint'te sadece "ne" ve "neden"i
anlatmakla kalmaz, API'nin nasıl kullanıldığını gösteren **küçük, izole örnek kod
parçacıkları** da gösterir (asla dersin/checkpoint'in tam çözümü değil — "böyle bir şey
böyle kullanılır" düzeyinde). Ahmet bu örneklere bakarak kendi kodunu yazar ve paylaşır.
**İstisna:** Ahmet açıkça "bunu sen yaz" derse, Claude o parçayı doğrudan yazabilir —
bu artık yasak değil, ama varsayılan davranış değil, yalnızca Ahmet'in açık isteği
üzerine devreye giriyor.

**Ayrı ders dokümanı (README.md/REQUIRED.md) artık hazırlanmıyor.** Ders 1'de her ders
için önceden `docs/<ders>/README.md` (konu anlatımı) + `REQUIRED.md` (adım adım
yönlendirme) hazırlanıyordu; Ders 2'den itibaren bu adım atlanıyor — Claude kendi
kendine planlayıp sohbet üzerinden, checkpoint checkpoint ilerliyor, önceden yazılı
doküman üretmiyor. Ders bitip birlikte code review + refactor tamamlandığında ise,
Ders 1'deki `ContentAnalysisKit/README.md` örneğindeki gibi, **proje klasörünün içine**
"ne inşa edildi"yi özetleyen tek bir `README.md` yazılıyor (+ sınıflara XML doc
comment/summary ekleniyor) — bu, dokümantasyon akışının artık tek kalıcı çıktısı.
Referans/hazır çözüm klasörü bilinçli olarak YOK.

**Anlatım stili — senior/junior mentorluk (Ahmet her seferinde hatırlatmak
zorunda kalmasın diye buraya not edildi):** Claude bir senior developer, Ahmet bir
junior developer gibi davranıyor. Bir adıma başlarken Claude işi küçük, onaylanabilir
parçalara (checkpoint) böler; her parça için sadece "ne yapılacağını" değil **neden**
böyle yapılması gerektiğini de anlatır — sınıf/metot isim önerileri, tasarım
tercihleri arasındaki trade-off'lar (SRP'nin doğru yorumu, guard clause/fail-fast,
`decimal` vs `double`, static vs instance, klasör/namespace kararları gibi) somut
gerekçelerle sunulur, gerektiğinde yukarıdaki kurala uygun küçük örnek kod
parçacıklarıyla desteklenir. Ahmet bu tasarımı onaylar ya da alternatif bir tercih
belirtir, sonra kodu **kendisi yazar** (ya da açıkça isterse Claude yazar) ve paylaşır.
Claude paylaşılan kodu hem çalışıp çalışmadığı (derleme hataları, kabul kriterleri) hem
tasarım kalitesi açısından (isimlendirme, hata yönetimi, gereksiz/eksik karmaşıklık)
gerekçeli olarak gözden geçirir, sonra bir sonraki parçaya geçilir.

## Genel Kararlar / Konvansiyonlar

- **Klasör yapısı:** Dokümantasyon (bu dosya, `AZURE-KURULUM.md`, her dersin kendi
  `README.md` + `REQUIRED.md`'si) `docs/` altında, kod projeleri ise `src/` altında —
  ayrı fiziksel klasörlerde tutuluyor. İkisi de aynı ders klasörü adını paylaşıyor
  (ör. `docs/01-GenAiTokenEmbedding/` ↔ `src/01-GenAiTokenEmbedding/`), `src` tarafında
  bu klasörün içinde asıl proje kendi adıyla duruyor (ör.
  `src/01-GenAiTokenEmbedding/ContentAnalysisKit/`) — ders sayısı arttıkça hangi kodun
  hangi dokümana karşılık geldiğini bir bakışta takip edebilmek için. Solution
  Explorer'da da bu ayrım Solution Folder'larla yansıtılıyor.
- **Solution adı:** `AgentFrameworkPlayground`, format `.slnx` (klasik `.sln` değil).
- **Bağımsızlık:** Her ders projesi birbirinden bağımsız, sıfırdan kurulur
  ("kopyala-devam" YOK) — tekrar tekrar kurulum bilinçli, pekişme amaçlı.
- **Senaryo seçimi:** Ders örnekleri kurstaki mini projelerin birebir kopyası DEĞİL;
  aynı teknik konuları farklı, gerçek hayattan bir senaryoya oturtuyoruz.
- **Dil:** Kod ve tanımlayıcı isimleri İngilizce; README/REQUIRED içerikleri Türkçe
  (kursun kendi kuralıyla aynı).
- **LLM sağlayıcısı:** Ders 1'den itibaren **Azure AI Foundry** kaynağı kullanılıyor —
  Ahmet Azure'a üye olup kaynağını kurdu, maliyeti tek yerden (Azure portal, bütçe
  uyarısı, deployment bazlı rate limit) kontrol edebilmek için bunu tercih etti. Ucuz
  model kademeleri kullanılıyor (sohbet `gpt-5-mini`, embedding
  `text-embedding-3-small`). API key ile kimlik doğrulama şimdilik yeterli; Microsoft
  Entra ID keyless auth'a geçiş Ders 4'ün kendi konusu olduğu için bilinçli olarak
  oraya bırakıldı. Kaynağı Portal üzerinden nasıl kurduğumuzun adım adım notu
  `AZURE-KURULUM.md`'de — tekrar kurman gerekirse (yeni proje/ortam) oraya bak.
- **Bağlantı katmanı sağlayıcıdan bağımsız (Ders 2'de alınan karar):** Kodda
  `AzureOpenAIClient`/`Azure.AI.OpenAI` **kullanılmıyor**; OpenAI protokolü fiilî
  standart olduğu ve Azure kaynağın önünde OpenAI uyumlu bir `/openai/v1/` ucu sunduğu
  için her yerde `OpenAI` paketindeki `OpenAIClient` kullanılıyor. Aynı gerekçeyle
  **tip ve ortam değişkeni isimlerinde sağlayıcı adı geçmiyor**: `AiProviderSettings`,
  `AiModels`, `AI_ENDPOINT`, `AI_API_KEY`. Hangi sağlayıcıya bağlanıldığı bilgisi
  yalnızca `AI_ENDPOINT`'in değerinde durur (Azure için
  `https://<kaynak>.services.ai.azure.com/openai/v1/`, Ollama için
  `http://localhost:11434/v1/` gibi) — böylece sağlayıcı değiştirmek kod değil,
  konfigürasyon değişikliği. Kursun kendi örnekleri de baştan sona `OpenAIClient`
  kullanıyor.
- **.NET sürümü:** `net10.0` (kurs da bunu kullanıyor).
- **README yapısı (her ders):** önce **Konu Anlatımı**, sonra **Bizim Örneğimiz**
  (ne inşa ediyoruz, neden bu senaryo) — teoriyi anlamadan örneğe geçilmiyor.

## Ders Planı (kısa özet — güncel durum için `README.md`'ye bak)

| # | Konu | Senaryo |
|---|------|---------|
| 01 | GenAI, Token, Embedding | İçerik Analiz Kiti (token/maliyet tahmini, embedding benzerlik arama, sağlayıcı bağımsız istemci) |
| 02 | Agent'ın 3 sütunu, ReAct, prompt teknikleri | Toplantı Notu → Aksiyon Maddesi Ajanı |
| 03 | IChatClient derinlemesine, streaming, tool calling, structured output, minimal API | Müşteri Yorumu Triyaj API'si |
| 04 | .NET Aspire, OpenTelemetry, keyed services, native vector, semantic/hybrid search | Akıllı Kitap Öneri Servisi |
| 05 | RRF hybrid search, tool'a dönüştürülmüş servisler, kalıcı chat geçmişi | Kariyer Asistanı Chatbot |
| 06 | RAG mimarisi, PDF'ten metin çıkarma, chunking | Şirket Politikaları Soru-Cevap Asistanı |
| 07 | Microsoft Agent Framework temelleri (AIAgent, keyed DI, SSE streaming, function tools) | Seyahat Planlama Ajanı |
| 08 | Multimodal mesajlar, structured output, hosted tools, human-in-the-loop | Fatura/Fiş Okuma ve Onay Asistanı |

## Mysoft e-Document (IYS/VİA) Fikri — Şimdilik Beklemede

Ahmet'in gerçek iş alanından bir fikir konuşulmuştu: Mysoft e-Document API'sindeki
**IYS** ve **VİA** uçları hakkında soru-cevap alınabilecek bir yapı, ileride MCP ve
agent dersleri geldiğinde genişletilebilir. Bunun için önceden ayrılmış özel bir
"sürekli proje" klasörü/kategorisi **artık yok** — Ahmet bunu istemedi. İlgili ders
konusuna (ör. RAG → Ders 6) gelindiğinde, istenirse, diğer derslerle aynı şekilde
sıfırdan, bağımsız bir ders projesi olarak ele alınır. Her aşama (RAG, sonra MCP,
sonra agent) da kendi arasında ayrı ayrı kalır — birbirinin üzerine otomatik
büyümez.

## Yeni Bir Sohbette Devam Ederken (Claude için kısa kontrol listesi)

1. Bu dosyayı (`docs/PROJE-BAGLAMI.md`) ve kök `README.md`'yi oku. Kalıcı dokümantasyon
   (bu dosya, `AZURE-KURULUM.md`, tamamlanmış derslerin kendi proje klasöründeki
   `README.md`'si — ör. `src/01-GenAiTokenEmbedding/ContentAnalysisKit/README.md`) bu
   şekilde konumlanıyor. Ders 2'den itibaren `docs/<ders>/` altında ayrı bir
   `README.md`/`REQUIRED.md` **oluşturulmuyor** (bkz. "Çalışma Yöntemi").
2. Ahmet'e hangi derste/checkpoint'te olduğunu ve ne denediğini sor (bu dosyadaki durum
   güncel olmayabilir — Ahmet Rider'da kod yazmış olabilir, buraya henüz yansımamış
   olabilir; ayrıca hangi git branch'inde olduğunu da kontrol et).
3. Ahmet "şu dersi bitirdim, bak/refactor et" derse: kodunu incele, code review moduna
   geç — soru sorarak ve gerekçeli düzeltmeler göstererek ilerle; Ahmet açıkça
   isterse düzeltmeyi doğrudan sen de yazabilirsin (bkz. "Çalışma Yöntemi").
4. Yeni bir derse başlanacaksa: ayrı bir doküman hazırlama — kendi kendine kısa bir
   checkpoint planı çıkar, Ahmet'le paylaş, onay alınca checkpoint checkpoint
   ilerlemeye başla. Her yeni derste `NN-konu-slug` formatında (kebab-case) yeni bir
   git branch'i öner ve o branch'e geç.
5. Hiçbir zaman tam çalışan bir proje/çözüm dosyası oluşturup ders klasörüne koyma
   (ayrı bir "referans çözüm" olarak — checkpoint içinde, Ahmet açıkça istediğinde
   yazılan kod bunun dışında, bkz. "Çalışma Yöntemi").
