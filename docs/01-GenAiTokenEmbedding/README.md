# Ders 1 — Generative AI, Token ve Embedding Temelleri

## Konu Anlatımı

**Generative AI (üretici yapay zeka)**, kendisine verilen bir girdiye (metin, görsel, ses)
bakarak yeni, daha önce var olmayan bir çıktı üreten model ailesidir. Biz bu solution
boyunca çoğunlukla büyük dil modelleriyle (LLM) çalışacağız: bir metin isteği (prompt)
veriyoruz, model de bir sonraki en olası kelimeleri art arda üreterek bir yanıt oluşturuyor.

**Token**, modelin metni işlerken kullandığı en küçük birimdir — bir kelime, bir kelime
parçası ya da bazen tek bir karakter olabilir. Modeller metni doğrudan harf harf değil,
token token okur ve üretir. Bu, iki pratik sonucu beraberinde getirir: (1) fiyatlandırma
genelde token başına yapılır, yani göndereceğiniz/alacağınız metin ne kadar uzunsa maliyet
o kadar artar; (2) her modelin bir "bağlam penceresi" (context window) sınırı vardır —
tek seferde işleyebileceği maksimum token sayısı. **Tokenizasyon**, bir metni bu token
birimlerine ayırma işlemidir; farklı modeller (ve farklı sağlayıcılar) farklı tokenizasyon
kuralları (BPE — Byte Pair Encoding gibi) kullanabilir, bu yüzden aynı metin farklı
modellerde farklı token sayısına denk gelebilir.

**Embedding**, bir metnin anlamını sabit uzunlukta bir sayı dizisine (vektöre) çevirme
işlemidir. Bu vektörler öyle üretilir ki, anlamca birbirine yakın iki metnin vektörleri de
uzayda birbirine yakın olur. İki vektör arasındaki yakınlığı ölçmenin en yaygın yolu
**cosine similarity (kosinüs benzerliği)**'dir: iki vektör arasındaki açının kosinüsünü
alır, -1 ile 1 arasında bir değer verir (1'e yakınsa çok benzer, 0'a yakınsa alakasız).
Embedding'in en büyük pratik faydası: bir arama sorgusuyla binlerce metni tek tek modele
sormadan, sadece vektörler üzerinde matematik yaparak "en yakın olanı" bulabilmenizdir.
Bu fikir, ilerleyen derslerde göreceğimiz semantic search ve RAG'ın da temelini oluşturuyor.

Son olarak **`IChatClient`** (Microsoft.Extensions.AI), .NET'in sağlayıcıdan bağımsız
sohbet istemcisi soyutlamasıdır — OpenAI, Azure OpenAI ya da başka bir sağlayıcı,
uygulama kodunuzda hep aynı arayüz arkasında görünür. Sağlayıcıyı değiştirmek, o
istemciyi nasıl kurduğunuzu değiştirmekten ibarettir; geri kalan kod hiç değişmez.

## Bizim Örneğimiz: İçerik Analiz Kiti

Dersteki mini projeyi birebir tekrarlamak yerine, bu üç kavramı (token/maliyet, embedding
benzerliği, sağlayıcı bağımsızlığı) gerçek bir iş problemine oturtuyoruz: bir
**içerik/blog ekibi**, yazdığı taslakları yayınlamadan önce şunları bilmek ister — bu
yazıyı LLM'e gönderirsek (özetletmek, etiketletmek için) yaklaşık kaça mal olur? Bu
konuyu arşivde daha önce yazmış mıyız (gereksiz tekrar / kopya içerikten kaçınmak için)?
Ve kullandığımız LLM sağlayıcısı şu an çalışıyor mu?

Üç modülden oluşuyor: **Token ve Maliyet Tahmini** (taslağı gerçek bir OpenAI BPE
tokenizer'ıyla, ağa hiç çıkmadan sayıp örnek fiyatlarla maliyet tahmini çıkarır — bu,
"tokenizasyon" kavramının somut, ölçülebilir hali), **En Çok Benzeyen Arşiv Yazıları**
(taslağı ve arşivdeki örnek yazıları embedding'e çevirip cosine similarity ile en yakın
olanları sıralar — "embedding = anlamın sayısal karşılığı" fikrinin çalışan bir
uygulaması), ve **Sağlayıcı Sağlık Kontrolü** (ortam değişkenlerine göre OpenAI ya da
Azure OpenAI'a bağlanıp tek satırlık bir sohbet isteği atar — sağlayıcıyı değiştirmek
için tek yapman gereken bir ortam değişkenini tanımlamak/tanımsız bırakmak).

## Nasıl İlerlenir

Kod burada yok — yönlendirme `REQUIRED.md` içinde. Önce yukarıdaki konu anlatımını,
sonra `REQUIRED.md`'yi oku, kendi projeni sıfırdan kur ve yaz. Takıldığında sor,
bitirdiğinde birlikte gözden geçirip refactor ederiz.

## Notlar / Öğrenilenler

_(Kendi notların, karşılaştığın zorluklar, "ben olsam farklı ne yapardım" gibi eklemeler için burası sana ait.)_
