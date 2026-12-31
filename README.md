# SkyRoute Logistics

[![CI](https://github.com/BilalVolkanTas/SkyRouteLogistics/actions/workflows/ci.yml/badge.svg)](https://github.com/BilalVolkanTas/SkyRouteLogistics/actions/workflows/ci.yml)

Uçuşları ve bu uçuşlara atanan kargo konteynerlerini yönetmek için geliştirilmiş web uygulaması. ASP.NET Core MVC, Entity Framework Core ve PostgreSQL kullanır. · [English](README_EN.md)

![Uçuş panosu](docs/pano.png)

## Özellikler

- Uçuş ve kargo konteyneri ekleme, düzenleme, silme
- Konteynerleri uçuşlara atama ve uçuş başına toplam yükü görme
- Uçuş verilerini JSON olarak sunan REST API
- Sunucu ve tarayıcı tarafında form doğrulama
- Her değişiklikte otomatik derleme ve test (GitHub Actions)

![Kargo konteynerleri](docs/kargo.png)

## Teknolojiler

C# · .NET 10 · ASP.NET Core MVC · Entity Framework Core · PostgreSQL · Bootstrap · xUnit

## Kurulum

.NET 10 SDK ve PostgreSQL gerekir. Bağlantı bilgisi `appsettings.json` yerine .NET User Secrets ile yalnızca kendi bilgisayarınızda saklanır.

```bash
git clone https://github.com/BilalVolkanTas/SkyRouteLogistics.git
cd SkyRouteLogistics

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=skyroute;Username=postgres;Password=YOUR_PASSWORD;Port=5432"

dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile http
```

Uygulama `http://localhost:5089` adresinde açılır.

## API

| İstek | Açıklama |
|---|---|
| `GET /api/flights` | Tüm uçuşlar, konteyner sayısı ve toplam yük (kg) |
| `GET /api/flights/{id}` | Tek uçuş ve konteynerleri; kayıt yoksa `404` |

```json
[
  {
    "id": 1,
    "flightNumber": "TK1920",
    "departure": "İstanbul",
    "destination": "Londra",
    "containerCount": 2,
    "totalWeight": 2100
  }
]
```

## Testler

```bash
dotnet test tests/SkyRouteLogistics.Tests
```

## Proje yapısı

```text
Controllers/   MVC ve API controller sınıfları
Dtos/          API yanıt modelleri
Models/        Veri modelleri ve DbContext
Migrations/    Veritabanı migration dosyaları
Views/         Razor sayfaları
tests/         xUnit testleri
```

## Sonraki adımlar

- Kullanıcı girişi ve rol bazlı yetkilendirme
- Uçuşlarda filtreleme ve sayfalama
- Docker ile çalıştırma

## Lisans

Tüm hakları saklıdır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.
