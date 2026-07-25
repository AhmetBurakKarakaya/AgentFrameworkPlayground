# AgentFrameworkPlayground

"Microsoft Agent Framework in Practice (.NET)" dersinde işlenen konuları, ders
dokümanlarındaki örnekleri birebir kopyalamadan, farklı ve gerçek hayattan senaryolarla
uygulayarak pekiştirmek için kurulmuş bir çalışma solution'ı.

**Önce [`docs/PROJE-BAGLAMI.md`](docs/PROJE-BAGLAMI.md) dosyasını oku** — özellikle bu projeye
yeni bir sohbette dönüyorsan. Çalışma yöntemini, konvansiyonları ve genel ders planını
orada tek yerde bulursun.

## Çalışma Yöntemi

**Varsayılan olarak kodu ben yazıyorum; Claude örneklerle anlatıyor.** Claude bir senior
developer, ben junior bir developer gibi ilerliyoruz: Claude işi küçük, onaylanabilir
**checkpoint**'lere böler, her checkpoint'te sadece "ne yapılacağını" değil **neden** öyle
yapıldığını da (tasarım tercihleri, trade-off'lar) gerekçeleriyle anlatır ve API'nin nasıl
kullanıldığını gösteren küçük, izole kod parçacıkları paylaşır — asla checkpoint'in tam
çözümünü değil. Ben bu örneklere bakarak kendi kodumu yazarım, Claude gözden geçirir,
sonra bir sonraki checkpoint'e geçeriz. **İstisna:** Açıkça "bunu sen yaz" dersem o parçayı
Claude doğrudan yazabilir.

Dokümantasyon `docs/` altında, kod ise `src/` altında — ayrı tutuluyor, ikisi de aynı ders
klasörü adını paylaşıyor (ör. `docs/01-GenAiTokenEmbedding/` ↔
`src/01-GenAiTokenEmbedding/ContentAnalysisKit/`).

**Ders 2'den itibaren ders başına ayrı `README.md`/`REQUIRED.md` hazırlanmıyor** — planlama
ve anlatım sohbet üzerinden, checkpoint checkpoint yürüyor. (Ders 1'de bu dosyalar
hazırlandığı için hâlâ duruyorlar.) Ders bitip birlikte code review + refactor
tamamlandığında, **proje klasörünün içine** "ne inşa edildi"yi özetleyen tek bir
`README.md` yazılıyor — dokümantasyon akışının tek kalıcı çıktısı bu. Hazır bir referans
çözüm klasörü **yok**, bilinçli olarak.

Her yeni derse `NN-konu-slug` formatında (kebab-case, ör. `01-genai-token-embedding`) yeni
bir git branch'i açılarak başlanıyor.

## Dersler

| # | Konu | Senaryo | Proje Tipi | Durum |
|---|------|---------|------------|-------|
| [01](docs/01-GenAiTokenEmbedding/README.md) · [yönlendirme](docs/01-GenAiTokenEmbedding/REQUIRED.md) | GenAI, Token, Embedding temelleri | İçerik Analiz Kiti — token/maliyet tahmini + embedding benzerlik arama + sağlayıcı bağımsız sağlık kontrolü | Konsol | Tamamlandı — code review yapıldı, `master`'a merge edildi |
| [02](src/02-AgentFundamentalsReAct/ActionItemAgent/README.md) | Agent'ın 3 sütunu, ReAct, prompt teknikleri | Toplantı Notu → Aksiyon Maddesi Ajanı — ekip dizini + göreli tarih araçlarıyla ReAct döngüsü | Konsol | Tamamlandı — code review yapıldı |
| 03 | IChatClient derinlemesine, streaming, tool calling, structured output, minimal API | Müşteri Yorumu Triyaj API'si | Konsol + API | Planlandı |
| 04 | .NET Aspire, OpenTelemetry, keyed services, native vector, semantic/hybrid search | Akıllı Kitap Öneri Servisi | API | Planlandı |
| 05 | RRF hybrid search, tool'a dönüştürülmüş servisler, kalıcı chat geçmişi | Kariyer Asistanı Chatbot | API | Planlandı |
| 06 | RAG mimarisi, PDF'ten metin çıkarma, chunking | Şirket Politikaları Soru-Cevap Asistanı | API | Planlandı |
| 07 | Microsoft Agent Framework temelleri (AIAgent, keyed DI, SSE streaming, function tools) | Seyahat Planlama Ajanı | Konsol + API | Planlandı |
| 08 | Multimodal mesajlar, structured output, hosted tools, human-in-the-loop | Fatura/Fiş Okuma ve Onay Asistanı | API | Planlandı |
