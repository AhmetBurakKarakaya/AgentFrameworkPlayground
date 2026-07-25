# Azure AI Foundry Kaynağı Kurulumu — Notlar

> Bu dosya, Azure OpenAI/Foundry kaynağını **nasıl kurduğumuzu** adım adım kaydetmek için
> var — ileride ikinci bir kaynak/abonelik açman gerekirse (ör. başka bir proje, başka bir
> ortam) buraya bakıp aynı yolu tekrar edebilirsin. Genel proje konvansiyonları için
> `PROJE-BAGLAMI.md`'ye bak.

Not: Azure Portal artık ayrı "Azure OpenAI" kaynağı yerine birleşik **AI Foundry**
kaynağı oluşturma akışını gösteriyor (ekranda "Atölye" olarak çevrilmiş — "Foundry"nin
Türkçe karşılığı). Sonuç aynı: bir Azure kaynağı + üzerinde model deploy edebileceğin bir
Foundry projesi.

## 1. Kaynak Oluşturma — "Temel Bilgiler" Sekmesi

Azure Portal'da "Azure AI Foundry" aratıp "Create/Oluştur" dedikten sonra açılan formda:

- **Abonelik:** zaten seçili bırak (`Azure subscription 1`).
- **Kaynak grubu:** zaten seçili bırak (ör. `rg-ahmetburakkarakaya-6422`) — yoksa "Yeni
  oluştur" ile bir tane aç.
- **Ad:** boş — buraya bir isim yaz. Bu isim endpoint URL'inin bir parçası olacağı için
  (ör. `https://<ad>.openai.azure.com/`) anlamlı ve nispeten kendine özgü bir şey seç.
  Öneri: `aoai-agentframework-playground` (küçük harf, boşluksuz, tire kullanılabilir).
- **Bölge:** `(US) East US` bırakılabilir — model kullanılabilirliği en geniş
  bölgelerden biri, `gpt-4o-mini` ve `text-embedding-3-small` burada mevcut.
- **Fiyatlandırma ayrıntılarının tamamını görüntüle:** sadece bilgi amaçlı link,
  tıklamana gerek yok.
- **İlk projeniz → Default project name:** `proj-default` bırakılabilir, istersen
  `agentframework-playground` gibi daha açıklayıcı bir isim de verebilirsin — önemli
  değil, sadece Foundry portalındaki proje adı olacak.
- **İçerik İnceleme İlkeleri:** bilgilendirme metni, bir aksiyon gerektirmiyor.

## 2. Diğer Sekmeler

Üstteki `Depolama`, `Inbound Networking`, `Outbound Networking`, `Identity`, `Şifreleme`,
`Etiketler` sekmelerinin hepsi **varsayılan ayarlarla bırakılabilir** — bu solution'daki
derslerin hiçbiri şu an özel ağ/kimlik/şifreleme ayarı gerektirmiyor (Microsoft Entra ID
keyless auth gibi konular Ders 4'te ayrı ele alınacak, o zaman gerekirse buraya geri
dönüp not güncellenir).

## 3. Oluşturma

En sona, `Gözden geçir ve oluştur` sekmesine geç. Azure doğrulamayı yapar (birkaç saniye
sürebilir), sorun yoksa `Oluştur` butonuna bas. Dağıtım birkaç dakika sürer; bitince
`Go to resource` ile kaynağın sayfasına gidilir.

## 4. Model Deploy Etme (Foundry Portal)

Kaynağın sayfasında "Go to Microsoft Foundry portal" (ya da benzeri) butonuyla
ai.azure.com'a geçilir. Sol menüden `Deployments` → `Deploy model`:

- **Sohbet modeli:** `gpt-4o-mini` (ya da bölgende varsa daha ucuz `gpt-4.1-nano` /
  `gpt-5-mini` / `gpt-5-nano`). Deployment adını not al (ör. `gpt-4o-mini-cheap`) —
  kodda model adı değil bu deployment adı kullanılacak.
- **Embedding modeli:** `text-embedding-3-small`. Deployment adını not al (ör.
  `embedding-small`).
- Deploy ederken "Tokens per Minute Rate Limit" alanını düşük tut (ör. 10-30K TPM) —
  maliyet/hız sınırlaması için.

### 4a. "Insufficient quota" / "Yetersiz kota" Hatası — Sık Karşılaşılan Sorun

`gpt-4o-mini` gibi popüler modeller özellikle yeni/deneme (Free Trial) Azure
aboneliklerinde ve yoğun bölgelerde (East US gibi) kota bulamayabiliyor. Denenecekler,
kolaydan zora:

1. **Deployment type'ı değiştir:** Model seçerken "Standard" ile "Global Standard"
   (bazen "DataZoneStandard") arasında seçim varsa, biri kotasız derse diğerini dene —
   ikisinin kota havuzu ayrı.
2. **Daha az talep gören bir model dene:** `gpt-4o-mini`/`gpt-4o` en çok tıkanan
   modeller. Test amaçlı `gpt-35-turbo` (eski ama çok ucuz, genelde kota bulmak kolay)
   ya da listede varsa `gpt-4.1-nano`/`gpt-5-nano` gibi daha yeni/az talep gören bir
   modeli dene — Ders 1 için hangi model olduğu önemli değil, akış aynı çalışır.
3. **Abonelik tipini kontrol et:** Azure Portal → `Subscriptions` → abonelik türüne
   bak. **"Free Trial"** ise, Azure OpenAI/Foundry bu tip aboneliklere çoğu zaman
   hiç ya da çok kısıtlı kota veriyor. **"Pay-As-You-Go"**'ya yükseltmek (yükseltmek
   başlı başına ücret getirmez, sadece kullandığın kadar öder hale gelirsin) genelde
   kotayı açıyor.
4. **Kota artışı talep et:** Foundry portalında `ai.azure.com/resource/quota`
   sayfasından mevcut kotanı görebilir, "Request quota"/"Kota talep et" ile artış
   isteyebilirsin.
5. **Son çare — farklı bölge:** Bazı kullanıcılar East US yerine `East US 2` ya da
   `West US 3` gibi bölgelerde kota bulduğunu bildirmiş. Bu, yeni bir kaynağı o
   bölgede oluşturmayı gerektirir (kaynak bölgesi sonradan değiştirilemiyor).

**Not:** Azure OpenAI/Foundry'de kalıcı, "tamamen ücretsiz" bir model kademesi yok —
ama `gpt-35-turbo` gibi çok ucuz modellerle Ders 1 ölçeğindeki testler (birkaç
istek) pratikte kuruşluk maliyetler. Aboneliğin hâlâ Azure'ın ilk kayıt kredisi
kapsamındaysa (varsa) bu testler o kredi bitene kadar zaten faturasız kalır.

## 5. Endpoint + Key Alma

İki yol var, ikisi de aynı kaynağın aynı key'ini verir:

- **Foundry portal (daha hızlı):** Deployment'ın `Ayrıntılar` sekmesinde `Uç nokta` ve
  `Anahtar` alanları zaten görünüyor.
- **Azure Portal:** kaynağın sayfasına dön, sol menüden `Keys and Endpoint`. `KEY 1`
  (ya da `KEY 2`) ve `Endpoint` değerlerini buradan kopyala.

**Dikkat — hangi endpoint'i kullanacaksın:** Projelerde sağlayıcıya özgü
`AzureOpenAIClient` yerine, OpenAI protokolünü konuşan `OpenAIClient` kullanılıyor
(gerekçesi: [`ContentAnalysisKit/README.md`](../src/01-GenAiTokenEmbedding/ContentAnalysisKit/README.md)
→ "Önemli tasarım kararları"). Bu istemci adresi olduğu gibi kullanır, kendisi path
eklemez — dolayısıyla ortam değişkenine kaynağın kökünü değil, **OpenAI uyumlu ucunu**
yazman gerekir:

```
https://<kaynak-adi>.services.ai.azure.com/openai/v1/
```

Yani portaldan aldığın base URL'in (`https://<kaynak-adi>.services.ai.azure.com/`)
sonuna `openai/v1/` eklenir. Deployment'ın `Uç nokta` alanında bazen görünen
`/openai/v1/responses` gibi uzun hâli **kullanma** — o, farklı bir API'nin (Responses
API) tam yolu.

## 6. Ortam Değişkeni Olarak Tanımlama (Windows)

Değişken isimleri bilinçli olarak sağlayıcıdan bağımsız (`AI_*`, `AZURE_OPENAI_*` değil):
hangi sağlayıcıya bağlanıldığı bilgisi kodda ve isimlerde değil, yalnızca bu değerlerde
durur. Böylece OpenAI'ye ya da yerel bir modele (Ollama) geçmek kod değişikliği değil,
bu iki satırı güncellemek demek.

PowerShell'de (yönetici gerekmez):

```powershell
[System.Environment]::SetEnvironmentVariable("AI_ENDPOINT", "https://<kaynak-adi>.services.ai.azure.com/openai/v1/", "User")
[System.Environment]::SetEnvironmentVariable("AI_API_KEY", "<key-degeri>", "User")
```

Tanımladıktan sonra **Rider'ı tamamen kapatıp yeniden aç** — çalışan bir uygulama yeni
ortam değişkenlerini görmez.

## 7. Maliyet Kontrolü

- Deployment'ta düşük TPM rate limit (yukarıda, adım 4).
- Azure Portal → `Cost Management + Billing` → `Budgets`: küçük bir bütçe (ör. $5-10)
  ve %80/%100'de e-posta uyarısı kur.

## Durum

- **Kaynak adı:** `abk-ai-resource` (tür: AI Foundry / AIServices)
- **Kaynak grubu:** `rg-ahmetburakkarakaya-6704`
- **Bölge:** East US
- **Base endpoint:** `https://abk-ai-resource.services.ai.azure.com/`
- **Kullanılan endpoint (`AI_ENDPOINT`):** `https://abk-ai-resource.services.ai.azure.com/openai/v1/`
- **Sohbet deployment:** `gpt-5-mini` (deployment adı = model adı, GlobalStandard,
  50.000 TPM / 50 RPM sınırı) — ilk denenen `gpt-4o-mini` kota hatası verdi,
  `gpt-4.1-nano` deprecated çıktı, `gpt-5-mini` sorunsuz deploy oldu.
- **Embedding deployment:** `text-embedding-3-small` (deployment adı = model adı,
  GlobalStandard, 500.000 TPM / 3.000 RPM sınırı)
- **Key:** Foundry portalındaki deployment `Ayrıntılar` sekmesinden ya da Azure
  Portal `Keys and Endpoint`'ten alındı — dosyalara yazılmadı (güvenlik), Windows'ta
  ortam değişkeni olarak tanımlandı.
