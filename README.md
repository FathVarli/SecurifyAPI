# SecurifyAPI

.NET 10.0 tabanlı, Clean Architecture prensiplerine uygun olarak geliştirilmiş RESTful API projesi.

## Mimari Yapı

Proje, **Clean Architecture** (Temiz Mimari) prensiplerini takip eden 4 katmanlı bir yapıya sahiptir:

```
SecurifyAPI.sln
├── SecurifyAPI/        # API Katmanı (Presentation)
├── Application/        # Uygulama Katmanı (Business Logic)
├── Infrastructure/     # Altyapı Katmanı (Data Access & Cross-Cutting)
└── Domain/             # Domain Katmanı (Core Entities)
```

### Katman Bağımlılıkları

```
SecurifyAPI (API)
    └── Application
        ├── Domain
        └── Infrastructure
            └── Domain
```

---

## Katman Detayları

### 1. Domain Katmanı

Uygulamanın çekirdek iş mantığını ve entity'lerini içerir. Hiçbir dış bağımlılığı yoktur.

```
Domain/
├── Common/
│   └── BaseEntity.cs       # Tüm entity'lerin temel sınıfı (Id, CreatedAt, UpdatedAt)
├── Entities/
│   └── User.cs             # Kullanıcı entity'si
└── Enums/
    └── Gender.cs           # Cinsiyet enum'u
```

**Temel Özellikler:**
- `BaseEntity`: Guid tipinde Id, CreatedAt ve UpdatedAt alanları
- Tüm entity'ler BaseEntity'den türer

### 2. Application Katmanı

İş mantığı, servisler ve DTO'ları içerir.

```
Application/
├── Dtos/
│   └── User/
│       ├── UserDto.cs          # Okuma DTO'su
│       ├── CreateUserDto.cs    # Oluşturma DTO'su
│       └── UpdateUserDto.cs    # Güncelleme DTO'su
├── Services/
│   └── User/
│       ├── IUserService.cs     # Servis arayüzü
│       └── UserService.cs      # Servis implementasyonu
└── Extensions/
    └── ServiceCollectionExtension.cs
```

**Özellikler:**
- Servis sınıfları iş mantığını yönetir
- DTO'lar API ile domain arasında veri transferini sağlar
- Unit of Work pattern ile çalışır

### 3. Infrastructure Katmanı

Veritabanı erişimi, harici servisler ve cross-cutting concern'leri içerir.

```
Infrastructure/
├── Persistence/
│   ├── AppDbContext.cs                 # EF Core DbContext
│   └── Repositories/
│       ├── IRepository.cs              # Generic repository arayüzü
│       ├── Repository.cs               # Generic repository implementasyonu
│       ├── IUnitOfWork.cs              # Unit of Work arayüzü
│       └── UnitOfWork.cs               # Unit of Work implementasyonu
├── Configurations/
│   ├── AppSettings/
│   │   ├── AppSettings.cs              # Konfigürasyon root sınıfı
│   │   └── PostgresqlSettings.cs       # PostgreSQL ayarları
│   └── Mapper/
│       ├── IMapperAdapter.cs           # Mapper abstraction
│       └── Mapster/
│           ├── MapsterAdapter.cs       # Mapster implementasyonu
│           └── Configuration/
│               └── MapsterConfig.cs    # Mapster konfigürasyonu
├── Helpers/
│   └── Results/                        # Custom result pattern
│       ├── Base/
│       │   ├── IResult.cs
│       │   ├── Result.cs
│       │   ├── IDataResult.cs
│       │   ├── DataResult.cs
│       │   └── StatusTypeEnum.cs
│       ├── Results/
│       │   ├── SuccessResult.cs
│       │   ├── ErrorResult.cs
│       │   ├── NotFoundResult.cs
│       │   └── UnauthorizedResult.cs
│       └── DataResults/
│           ├── SuccessDataResult.cs
│           ├── ErrorDataResult.cs
│           ├── NotFoundDataResult.cs
│           └── UnauthorizedDataResult.cs
└── Extensions/
    └── ServiceCollectionExtension.cs
```

**Özellikler:**
- Generic Repository Pattern
- Unit of Work Pattern (Transaction yönetimi)
- Mapster ile object mapping
- Custom Result Pattern

### 4. API Katmanı (SecurifyAPI)

HTTP endpoint'leri ve uygulama başlatma yapılandırması.

```
SecurifyAPI/
├── Controllers/
│   └── UserController.cs       # RESTful User endpoint'leri
├── Program.cs                  # Uygulama başlangıç noktası
├── appsettings.json            # Uygulama ayarları
└── appsettings.Development.json
```

---

## Kullanılan Teknolojiler

| Teknoloji | Versiyon | Açıklama |
|-----------|----------|----------|
| .NET | 10.0 | Framework |
| Entity Framework Core | 10.0.2 | ORM |
| PostgreSQL (Npgsql) | 10.0.0 | Veritabanı |
| Mapster | 10.0.0-pre01 | Object Mapping |
| Swashbuckle | 10.1.0 | Swagger/OpenAPI |

---

## Tasarım Desenleri

- **Clean Architecture**: Katmanlı mimari ile sorumlulukların ayrımı
- **Repository Pattern**: Veri erişim katmanı soyutlaması
- **Unit of Work Pattern**: Transaction yönetimi
- **Dependency Injection**: Bağımlılık enjeksiyonu
- **Result Pattern**: İşlem sonuçları için özel tipler
- **DTO Pattern**: Veri transfer nesneleri
- **Adapter Pattern**: Mapper soyutlaması

---

## API Endpoint'leri

### User Controller

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| GET | `/user/{id}` | ID'ye göre kullanıcı getir |
| GET | `/users` | Tüm kullanıcıları listele |
| POST | `/user` | Yeni kullanıcı oluştur |
| PUT | `/user` | Kullanıcı güncelle |
| DELETE | `/user/{id}` | Kullanıcı sil |

---

## Kurulum

### Gereksinimler
- .NET 10.0 SDK
- PostgreSQL

### Veritabanı Konfigürasyonu

`appsettings.json` dosyasında PostgreSQL bağlantı ayarlarını yapılandırın:

```json
{
  "PostgresqlSettings": {
    "ConnectionString": "Host=localhost;Port=5432;Database=securifydb;Username=postgres;Password=your_password"
  }
}
```

### Çalıştırma

```bash
# Projeyi derle
dotnet build

# API'yi çalıştır
dotnet run --project SecurifyAPI
```

Swagger UI: `https://localhost:{port}/swagger`

---

## Proje Yapısı Özeti

```
SecurifyAPI/
│
├── Domain/                     # Core - Bağımlılık yok
│   ├── Entities/               # İş nesneleri
│   ├── Common/                 # Ortak sınıflar
│   └── Enums/                  # Sabitler
│
├── Application/                # Use Cases
│   ├── Services/               # İş mantığı servisleri
│   ├── Dtos/                   # Veri transfer nesneleri
│   └── Extensions/             # DI kayıtları
│
├── Infrastructure/             # External Concerns
│   ├── Persistence/            # Veritabanı erişimi
│   ├── Configurations/         # Ayar sınıfları
│   ├── Helpers/                # Yardımcı sınıflar
│   └── Extensions/             # DI kayıtları
│
└── SecurifyAPI/                # Entry Point
    ├── Controllers/            # HTTP endpoint'leri
    └── Program.cs              # Başlangıç konfigürasyonu
```

---
