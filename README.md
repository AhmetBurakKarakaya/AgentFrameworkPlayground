# AgentFrameworkPlayground

"Microsoft Agent Framework in Practice (.NET)" dersinde işlenen konuları, ders
dokümanlarındaki örnekleri birebir kopyalamadan, farklı ve gerçek hayattan senaryolarla
uygulayarak pekiştirmek için kurulmuş bir çalışma solution'ı.

**Önce [`docs/PROJE-BAGLAMI.md`](docs/PROJE-BAGLAMI.md) dosyasını oku** — özellikle bu projeye
yeni bir sohbette dönüyorsan. Çalışma yöntemini, konvansiyonları ve genel ders planını
orada tek yerde bulursun.

## Çalışma Yöntemi

**Kodu Claude yazmıyor, ben yazıyorum.** Dokümantasyon `docs/` altında, kod ise `src/`
altında — ayrı tutuluyor. Her dersin `docs/<ders-klasörü>/` altında iki dosyası var:

- `README.md` — dersin kavramlarının anlatımı (önce bunu oku, kavramları anlamadan
  koda geçme).
- `REQUIRED.md` — adım adım yönlendirme: ne yapacağım, hangi sırayla, ipuçları, küçük
  örnek kod parçacıkları (API'nin nasıl kullanıldığını gösteren kalıplar — dersin tam
  çözümü DEĞİL). Kendi kodumu bu dosyayı okuyarak, anlayarak, neyi neden yaptığımı
  bilerek kendim yazıyorum. Karşılık gelen kod projesi ise aynı isimli `src/` alt
  klasöründe, kendi proje adıyla (ör. `src/01-GenAiTokenEmbedding/ContentAnalysisKit/`).

Takıldığımda Claude'a soruyorum, o bana ipucu veriyor (direkt kod yazmıyor). Bitirdiğimde
birlikte kısa bir code review + refactor yapıyoruz — döngünün son adımı bu. Hazır bir
referans çözüm klasörü **yok**, bilinçli olarak.

## Dersler

| # | Konu | Senaryo | Proje Tipi | Durum |
|---|------|---------|------------|-------|
| [01](docs/01-GenAiTokenEmbedding/README.md) · [yönlendirme](docs/01-GenAiTokenEmbedding/REQUIRED.md) | GenAI, Token, Embedding temelleri | İçerik Analiz Kiti — token/maliyet tahmini + embedding benzerlik arama + sağlayıcı bağımsız sağlık kontrolü | Konsol | Tamamlandı — code review yapıldı, `master`'a merge edildi |
| 02 | Agent'ın 3 sütunu, ReAct, prompt teknikleri | Toplantı Notu → Aksiyon Maddesi Ajanı | Konsol | Sırada |
| 03 | IChatClient derinlemesine, streaming, tool calling, structured output, minimal API | Müşteri Yorumu Triyaj API'si | Konsol + API | Planlandı |
| 04 | .NET Aspire, OpenTelemetry, keyed services, native vector, semantic/hybrid search | Akıllı Kitap Öneri Servisi | API | Planlandı |
| 05 | RRF hybrid search, tool'a dönüştürülmüş servisler, kalıcı chat geçmişi | Kariyer Asistanı Chatbot | API | Planlandı |
| 06 | RAG mimarisi, PDF'ten metin çıkarma, chunking | Şirket Politikaları Soru-Cevap Asistanı | API | Planlandı |
| 07 | Microsoft Agent Framework temelleri (AIAgent, keyed DI, SSE streaming, function tools) | Seyahat Planlama Ajanı | Konsol + API | Planlandı |
| 08 | Multimodal mesajlar, structured output, hosted tools, human-in-the-loop | Fatura/Fiş Okuma ve Onay Asistanı | API | Planlandı |
