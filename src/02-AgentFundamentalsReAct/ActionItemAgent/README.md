# ActionItemAgent

Ders 2 (`02-AgentFundamentalsReAct`) kapsamında geliştirilen konsol uygulaması. Amaç, bir
**agent**'ın üç sütununu — akıl yürütme/karar verme, araç kullanımı, bağlam farkındalığı — ve
**ReAct** döngüsünü gerçek bir senaryoda uçtan uca deneyimlemek.

Senaryo: **Toplantı notu → aksiyon maddesi listesi.** Serbest metin bir toplantı notu veriliyor,
agent bunu "kim, ne, ne zamana kadar" üçlüsünden oluşan yapılandırılmış bir listeye çeviriyor.

## İçindekiler

- [Ne yapıldı](#ne-yapıldı)
- [Klasör yapısı](#klasör-yapısı)
- [Akış — ReAct döngüsü](#akış--react-döngüsü)
- [Modül 1 — Providers](#modül-1--providers)
- [Modül 2 — ActionItems](#modül-2--actionitems)
- [Modül 3 — Agent](#modül-3--agent)
- [Önemli tasarım kararları ve neden](#önemli-tasarım-kararları-ve-neden)
- [Bilinen kısıtlar](#bilinen-kısıtlar)
- [Çalıştırma](#çalıştırma)

## Ne yapıldı

Toplantı notundaki iki tür belirsizliği çözen bir agent:

1. **Kişi belirsizliği** — notta "Ayşe" yazıyor, ekipte iki Ayşe var. Agent ekip dizininde arama
   yapıyor, iki adayı da görüyor ve işin konusundan ("API **testleri**") doğru kişiyi seçiyor.
2. **Göreli tarih** — notta "cumaya kadar" yazıyor. Agent bunu kendi hesaplamıyor; toplantı
   tarihini referans alan bir araca soruyor ve gerçek takvim tarihini alıyor.

Kritik nokta şu: bu iki işi de **kod yapmıyor, model karar veriyor**; kodun sağladığı şey
araçlar ve kurallar. Agent = LLM + instructions + tools + loop.

## Klasör yapısı

```
ActionItemAgent/
├── Program.cs                      # composition root + demo akışı
├── Providers/                      # AI sağlayıcısına nasıl bağlanılır
│   ├── EnvVarNames.cs              # AI_ENDPOINT, AI_API_KEY
│   ├── AiModels.cs                 # kullanılacak model adı
│   ├── AiProviderSettings.cs       # ortamdan okunmuş, doğrulanmış ayarlar
│   └── ChatClientFactory.cs        # IChatClient üretimi
├── ActionItems/                    # senaryonun kavramları — LLM'den habersiz
│   ├── ActionItem.cs               # kim, ne, ne zamana kadar
│   ├── TeamMember.cs               # ad, e-posta, rol
│   ├── TeamDirectory.cs            # sahte ekip dizini + arama
│   └── DueDateResolver.cs          # göreli tarih ifadesi → takvim tarihi
└── Agent/                          # LLM ile temas eden tek yer
    ├── ActionItemTools.cs          # yerel sınıflar → AIFunction
    ├── ActionItemAgentFactory.cs   # persona, kurallar, agent kurulumu
    └── ActionItemParser.cs         # cevap metni → ActionItem[]
```

Klasörler **özellik bazlı**, katman bazlı değil: adları "bu ne işe yarıyor"u söylüyor. Bağımlılık
yönü yine de tek yönlü — `ActionItems/` hiçbir zaman `Agent/` ya da `Providers/`'ı tanımaz, yani
senaryonun kavramları LLM'den ve sağlayıcıdan izole kalır.

## Akış — ReAct döngüsü

```
Toplantı notu (serbest metin)
        │
        ▼
   agent.RunAsync(note)
        │
        ├─► model: "Ayşe kim?"        → FindTeamMembers("Ayşe")   → 2 aday
        ├─► model: "cuma ne demek?"   → ResolveDueDate("cuma")    → 2026-07-24
        ├─► model: "Mehmet kim?"      → FindTeamMembers("Mehmet") → 1 kişi
        │   ... (her isim ve her tarih için tekrar)
        └─► model: bağlamla karar verir, JSON üretir
        │
        ▼
   ActionItemParser → ActionItem[]
```

Tek bir `RunAsync` çağrısı 10'dan fazla HTTP isteği tetikler. Döngüyü **framework yönetir**:
model "şu aracı çağır" der, framework metodu çalıştırır, sonucu modele geri verir, model tekrar
düşünür. Elle `Thought/Action/Observation` metni ayrıştırmak gerekmez.

## Modül 1 — Providers

| Sınıf | Sorumluluk |
|---|---|
| `EnvVarNames` | Ortam değişkeni isimlerini (`AI_ENDPOINT`, `AI_API_KEY`) sabitler. |
| `AiModels` | Kullanılacak model adını (`gpt-5-mini`) sabitler. |
| `AiProviderSettings` | Ortamdan okuyup doğrulanmış bir ayar nesnesi üretir (`FromEnvironment`); `PrintMembers` ile API anahtarının `ToString()` çıktısına sızmasını engeller. |
| `ChatClientFactory` | `OpenAIClient`'ı bir kez kurar, `Microsoft.Extensions.AI` soyutlaması olan `IChatClient` döner. |

Ders 1'deki `Providers/` katmanıyla aynı mantık, sıfırdan kuruldu (kopyala-devam yok) — ama
embedding tarafı olmadan, çünkü bu derste embedding kullanılmıyor.

## Modül 2 — ActionItems

| Tip | Sorumluluk |
|---|---|
| `ActionItem` (record) | Bir aksiyon maddesi: `Assignee`, `Description`, `DueDate`. |
| `TeamMember` (record) | Dizindeki bir kişi: `FullName`, `Email`, `Role`. |
| `TeamDirectory` | Koda gömülü sahte ekip listesinde kısmi isimle arama yapar; **liste** döner. |
| `DueDateResolver` | `"cuma"`, `"yarın"`, `"haftaya"`, `"ay sonu"` gibi ifadeleri toplantı tarihine göre çözer; tanımadığını `null` döner. |

Bu klasördeki hiçbir tip `Microsoft.Extensions.AI` ya da `OpenAI` bilmez — sıradan, tek başına
test edilebilir C# sınıflarıdır. LLM'e bağlanmaları `Agent/`'ın işidir.

## Modül 3 — Agent

| Sınıf | Sorumluluk |
|---|---|
| `ActionItemTools` | `TeamDirectory` ve `DueDateResolver`'ı `[Description]` attribute'larıyla sarmalayıp `AIFunctionFactory` ile `AITool` listesine çevirir. |
| `ActionItemAgentFactory` | Persona + araç kuralları + belirsizlik politikası + çıktı formatını birleştirip `AsAIAgent` ile agent'ı kurar. |
| `ActionItemParser` | Modelin metin cevabını `ActionItem[]`'e çevirir; markdown kod bloğuna karşı savunması vardır. |

### instructions'ta kullanılan prompt teknikleri

| Bölüm | Teknik | Ne işe yarıyor |
|---|---|---|
| "Sen deneyimli bir proje koordinatörüsün" | **Persona** | Çıktının tonunu ve modelin neye dikkat edeceğini belirler |
| Görev tanımı | **Zero-shot** | Örnek vermeden doğrudan görev tarifi |
| "HER isim için… ASLA kendin hesaplama" | **ReAct yönlendirmesi** | Modeli araçları kullanmaya zorlar |
| Belirsizlik kuralları | Karar politikası | İki aday geldiğinde ne yapılacağını modele bırakmaz |
| Çıktı şeması + örnek | **Few-shot** | Format tutarlılığını belirgin şekilde artırır |

## Önemli tasarım kararları ve neden

- **Araçlar exception fırlatmaz, "başarısızlığı veri olarak" döndürür.** `TeamDirectory` eşleşme
  yoksa boş liste, `DueDateResolver` çözemezse `null` döner. Exception fırlatılsaydı model bunu
  göremez, sadece çağrının başarısız olduğunu bilirdi; ne yapacağını kestiremezdi.
- **`TeamDirectory` tekil sonuç değil liste döner.** Aynı ada sahip iki kişi olduğunda kararı kod
  değil model verir — çünkü toplantının bağlamını (işin konusu) okuyan taraf odur. Araçların işi
  belirsizliği çözmek değil, dürüstçe raporlamak.
- **`meetingDate` araç imzasında yok, constructor'da.** Model her çağrıda toplantı tarihini kendi
  yazsaydı hata yapabilirdi; oysa o tarih bizde kesin olarak var. Modelden yalnızca bilmediğin
  şeyi iste — her parametre bir hata fırsatıdır.
- **`DueDateResolver` referans tarihi parametre alır, `DateTime.Today` kullanmaz.** Not toplantıdan
  günler sonra işlenebilir; ayrıca sistem saatine gizli bağımlılık fonksiyonu test edilemez kılardı.
- **`DateOnly?`, `DateTime` değil.** Teslim tarihi bir gündür, bir an değil; saat bileşeni var
  olmayan bir hassasiyet uydurur ve saat dilimi sorununu getirir. Nullable olması ise "her aksiyon
  maddesinin tarihi yoktur" gerçeğini sihirli bir değer yerine tipte temsil eder.
- **Gün adları önek eşleşmesiyle aranır, bu yüzden sıralama kritiktir.** `"cumartesi"` ve
  `"pazartesi"`, kendilerini önekleyen `"cuma"` ve `"pazar"`dan önce gelmek zorunda — aksi hâlde
  cumartesi sessizce cumaya dönüşür. Bu yüzden `Dictionary` değil sıralı dizi kullanıldı.
- **Türkçe kültürle karşılaştırma.** `"ışıl"` araması `"Işıl Korkmaz"`ı bulur; invariant kültürle
  bulamazdı, çünkü Türkçede `I`'nın küçüğü `ı`, `İ`'nin küçüğü `i`'dir.
- **`[Description]` metinleri yorum değil, talimattır.** `AIFunctionFactory` bunları modele giden
  JSON şemasına koyar; model kodu değil yalnızca bu metinleri görür.
- **Sağlayıcı bağımsızlığı isimlendirmeye kadar taşındı.** Kodda `Azure` geçmez; hangi sağlayıcıya
  bağlanıldığı yalnızca `AI_ENDPOINT`'in değerinde durur (Azure için `.../openai/v1/`, Ollama için
  `http://localhost:11434/v1/`). Sağlayıcı değiştirmek kod değil, konfigürasyon değişikliğidir.
- **`Microsoft.Agents.AI.OpenAI` paketi eklenmedi.** `AsAIAgent`'ın `IChatClient` üzerindeki
  overload'u temel `Microsoft.Agents.AI` paketinde; diğer paket yalnızca kullanılmayan bir kısayol
  sunuyor. Doğrudan kullanılmayan paket referanslanmaz.

## Bilinen kısıtlar

Bunlar hata değil, bilinçli olarak bu dersin kapsamı dışında bırakılan noktalar:

- **Çıktı formatı prompt ile isteniyor, garanti edilmiyor.** Model çoğu zaman uyar ama uymak
  zorunda değildir; kod bloğuna sarabilir ya da başına cümle ekleyebilir. `ActionItemParser` bunu
  tolere eder, ama asıl çözüm **structured output**'tur (şemayı modele kısıt olarak vermek) —
  Ders 3'ün konusu. `Microsoft.Agents.AI` bunu `ChatClientAgent.RunAsync<T>` ile de sunuyor.
- **`ActionItem` ile prompt arasında sessiz bir bağ var.** Record'a yeni bir alan eklenirse
  instructions'taki JSON şablonunu da elle güncellemek gerekir; derleyici uyarmaz. Structured
  output bu tekrarı ortadan kaldırır.
- **Otomatik test yok.** `DueDateResolver` ve `TeamDirectory` saf ve deterministik oldukları için
  test edilmeye çok uygun; geliştirme sırasında elle doğrulandılar ama kalıcı test yazılmadı.
  Somut risk: gün adları dizisinin sırası bozulursa cumartesi sessizce cumaya döner.
- **Ekip dizini koda gömülü.** Gerçek bir kurulumda yerini Entra ID, LDAP ya da bir veritabanı alır.
- **`ActionItemTools.All` değiştirilebilir bir `IList` döner.** `ChatOptions.Tools` bu tipi
  beklediği için böyle; çağıran listeyi değiştirirse önbelleklenen iç liste bozulur.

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

Örnek toplantı notu ve toplantı tarihi `Program.cs` içinde sabit olarak duruyor; farklı senaryolar
denemek için oradaki metni değiştirmek yeterli.
