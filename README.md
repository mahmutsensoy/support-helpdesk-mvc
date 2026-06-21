# Destek Merkezi

Şirket içi IT destek süreçlerini yönetmek için geliştirilmiş bir web uygulamasıdır. Çalışanlar destek talebi oluşturabilir; destek ekibi talepleri listeleyip durumlarını güncelleyebilir. Sık sorulan sorular ise bilgi bankasında yer alır.

**Canlı Websitesi:** https://supporthelpdeskmvc.marcatsoftware.com

## Uygulama Ne Yapar?

Destek Merkezi, küçük ve orta ölçekli bir IT biriminin günlük işlerini tek panelden takip etmesini sağlar.

**Ana sayfa (özet)** — Açık, işlemde ve kapalı talep sayıları tek bakışta görülür. Son gelen talepler listelenir.

**Talepler** — Yeni destek kaydı açılır; mevcut talepler listelenir, detayı görüntülenir, düzenlenir veya silinir. Her talebin durumu *Açık*, *İşlemde* veya *Kapalı* olarak işaretlenir.

**Bilgi bankası** — VPN, e-posta, yazıcı gibi konularda hazır SSS makaleleri okunur; tekrarlayan sorulara hızlı yanıt verilir.

Veriler `Data` klasöründeki JSON dosyalarında saklanır; harici veritabanı kurulumu gerekmez.

## Teknolojiler

- ASP.NET Core 8 · MVC
- C#
- Bootstrap 5
- JSON dosya tabanlı veri katmanı

## Ekran Görüntüleri

![Destek özeti](docs/screenshots/1.png)

![Talepler](docs/screenshots/2.png)

![Talep detayı](docs/screenshots/3.png)

![Yeni talep](docs/screenshots/4.png)

![Bilgi bankası](docs/screenshots/5.png)

![Makale detayı](docs/screenshots/6.png)

## Çalıştırma

```bash
cd SupportHelpdesk.Web
dotnet run
```

Uygulama `http://localhost:8002` adresinde açılır.

## Proje Yapısı

```
SupportHelpdesk.sln
SupportHelpdesk.Web/
├── Controllers/     Home, Tickets, Knowledge
├── Models/          Ticket, Article
├── Services/        JsonDataService
├── Data/            tickets.json, articles.json
└── Views/
```
