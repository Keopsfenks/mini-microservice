# Mini-Microservice - Microservices E-Commerce Platform

## 🏗️ Proje Mimarisi

Bu proje, modern mikroservis mimarisi kullanılarak geliştirilmiş kapsamlı bir e-ticaret platformudur. Clean Architecture, Domain-Driven Design (DDD), CQRS ve Event Sourcing desenleri uygulanmıştır.

## 📋 Teknoloji Stack

### Backend (.NET 9.0)

- **API Gateway**: Ocelot ile mikroservis yönlendirme
- **Auth Service**: JWT tabanlı kimlik doğrulama ve RBAC yetkilendirme
- **Catalog Service**: Ürün kataloğu yönetimi
- **Logger Service**: Merkezi loglama sistemi
- **Message Broker**: RabbitMQ ile asenkron iletişim
- **Database**: PostgreSQL
- **ORM**: Entity Framework Core
- **Logging**: Serilog + SEQ + Elasticsearch
- **Documentation**: OpenAPI/Swagger + Scalar

### Frontend (Next.js 15.5.2)

- **Home Zone** (Port 3000): Ana sayfa ve ürün listesi
- **Cart Zone** (Port 3001): Sepet yönetimi
- **Admin Zone** (Port 3002): Yönetim paneli
- **UI Framework**: React 19.1.0
- **Styling**: Tailwind CSS
- **State Management**: TanStack Query
- **HTTP Client**: Axios

### Infrastructure

- **Containerization**: Docker & Docker Compose
- **Database**: PostgreSQL 16
- **Message Queue**: RabbitMQ 3.13
- **Logging**: SEQ + Elasticsearch + Kibana
- **Load Balancing**: API Gateway ile trafik yönlendirme

## 🚀 Başlatma Talimatları

### Ön Gereksinimler

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (Windows için)
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [Git](https://git-scm.com/)

### 1. Projeyi Klonlayın

```bash
git clone <repository-url>
cd mini-microservice
```

### 2. Branch'i Kontrol Edin

```bash
# Production branch'ine geçin
git checkout prod/v1.0.0

# Veya development için
git checkout dev
```

### 3. Migration Dosyalarını Oluşturun (İlk Kurulum)

**Windows için:**
```batch
setup-migrations.bat
```

**Linux/MacOS için:**
```bash
chmod +x setup-migrations.sh
./setup-migrations.sh
```

### 4. Migration Kontrolü (Opsiyonel)

Başlatmadan önce migration'ların hazır olup olmadığını kontrol edebilirsiniz:

**Windows için:**
```batch
check-migrations.bat
```

**Linux/MacOS için:**
```bash
chmod +x check-migrations.sh
./check-migrations.sh
```

### 5. Hızlı Başlatma

**Windows için:**
```batch
start.bat
```

**Linux/MacOS için:**
```bash
chmod +x start.sh
./start.sh
```

### 6. Docker ile Başlatma (Manuel)

```bash
# Tüm servisleri başlat (migrations otomatik çalışacak)
docker compose up --build

# Arka planda çalıştırmak için
docker compose up --build -d
```

### 5. Manuel Başlatma (Geliştirme için)

#### Infrastructure Servisleri (Önce bunları başlatın)

```bash
# Sadece infrastructure servisleri
docker compose up postgres rabbitmq seq elasticsearch kibana -d
```

#### Backend Servisleri

```bash
# Auth Service
cd src/backend/Services/Auth/Auth.Api
dotnet run

# Catalog Service
cd src/backend/Services/Catalog/Catalog.Api
dotnet run

# Logger Service
cd src/backend/Services/Logger/Logger.Api
dotnet run

# API Gateway
cd src/backend/ApiGateway
dotnet run
```

#### Frontend Uygulamaları

```bash
# Home Zone
cd src/frontend/home-zone
npm install
npm run dev

# Cart Zone
cd src/frontend/cart-zone
npm install
npm run dev

# Admin Zone
cd src/frontend/admin-zone
npm install
npm run dev
```

## 🔗 Servis Portları

### Backend Services

- **API Gateway**: http://localhost:5000
- **Auth Service**: http://localhost:5001
- **Catalog Service**: http://localhost:5002
- **Logger Service**: http://localhost:5003

### Frontend Applications

- **Home Zone**: http://localhost:3000
- **Cart Zone**: http://localhost:3001
- **Admin Zone**: http://localhost:3002

### Infrastructure Services

- **PostgreSQL**: localhost:5432
- **RabbitMQ Management**: http://localhost:15672 (admin/admin123)
- **SEQ Logging**: http://localhost:5341 (Admin123!)
- **Elasticsearch**: http://localhost:9200
- **Kibana**: http://localhost:5601

## 📊 Monitoring & Logging

### SEQ (Structured Logging)

- **URL**: http://localhost:5341
- **Username**: Admin
- **Password**: Admin123!

### Kibana (Log Analytics)

- **URL**: http://localhost:5601
- Elasticsearch entegrasyonu ile detaylı log analizi

### RabbitMQ Management

- **URL**: http://localhost:15672
- **Username**: admin
- **Password**: admin123

## 🗄️ Database Migrations

Proje başlatıldığında migrations otomatik olarak çalışır:

### Auth Service

- User management tables
- Role ve permission seeding
- JWT blacklist tablosu

### Catalog Service

- Product catalog tables
- Category management
- Sample data seeding

### Logger Service

- Log event storage
- Audit trail tables

## 🔐 Default Kullanıcılar

Auth service başlatıldığında otomatik olarak oluşturulur:

```
Admin User:
- Email: admin@kayra.com
- Password: Admin123!
- Role: SuperAdmin

Manager User:
- Email: manager@kayra.com
- Password: Manager123!
- Role: Manager
```

## 🏗️ Proje Yapısı

```
mini-microservice/
├── src/
│   ├── backend/
│   │   ├── ApiGateway/                 # API Gateway (Ocelot)
│   │   ├── Services/
│   │   │   ├── Auth/                   # Kimlik doğrulama servisi
│   │   │   │   ├── Auth.Api/
│   │   │   │   ├── Auth.Application/
│   │   │   │   ├── Auth.Domain/
│   │   │   │   └── Auth.Infrastructure/
│   │   │   ├── Catalog/                # Ürün kataloğu servisi
│   │   │   │   ├── Catalog.Api/
│   │   │   │   ├── Catalog.Application/
│   │   │   │   ├── Catalog.Domain/
│   │   │   │   └── Catalog.Infrastructure/
│   │   │   └── Logger/                 # Merkezi loglama servisi
│   │   │       ├── Logger.Api/
│   │   │       ├── Logger.Application/
│   │   │       ├── Logger.Domain/
│   │   │       └── Logger.Infrastructure/
│   │   └── Shared/                     # Ortak kütüphaneler
│   │       ├── Shared.Contracts/
│   │       └── Shared.Infrastructure/
│   └── frontend/
│       ├── home-zone/                  # Ana sayfa uygulaması
│       ├── cart-zone/                  # Sepet uygulaması
│       └── admin-zone/                 # Admin paneli
├── docker-compose.yml                  # Container orchestration
├── global.json                         # .NET SDK version
├── setup-migrations.sh                 # Linux/Mac migration script
├── setup-migrations.bat                # Windows migration script
├── check-migrations.sh                 # Linux/Mac migration check
├── check-migrations.bat                # Windows migration check
├── start.sh                           # Linux/Mac quick start
├── start.bat                          # Windows quick start
└── mini-microservice.sln              # Solution file
```

## 🎯 Özellikler

### Backend Özellikler

- ✅ JWT tabanlı kimlik doğrulama
- ✅ Role-based access control (RBAC)
- ✅ API Gateway ile reverse proxy
- ✅ CQRS pattern implementation
- ✅ Event-driven architecture
- ✅ Saga pattern for distributed transactions
- ✅ Database-per-service pattern
- ✅ Centralized logging with correlation IDs
- ✅ Health checks
- ✅ Rate limiting
- ✅ API documentation (OpenAPI/Swagger)

### Frontend Özellikler

- ✅ Multi-zone architecture
- ✅ Responsive design
- ✅ State management with TanStack Query
- ✅ Type-safe API calls
- ✅ Modern React 19 features
- ✅ Tailwind CSS styling
- ✅ SEO optimization

## 🧪 Testing

```bash
# Backend unit tests
dotnet test

# Frontend tests
npm test
```

## 📝 API Documentation

Her servis çalıştırıldığında otomatik olarak API dokümantasyonu oluşturulur:

- **Auth API**: http://localhost:5001/scalar/v1
- **Catalog API**: http://localhost:5002/scalar/v1
- **Logger API**: http://localhost:5003/scalar/v1

## 🔧 Development

### Backend Development

```bash
# Sadece infrastructure servisleri çalıştır
docker compose up postgres rabbitmq seq elasticsearch kibana -d

# Her servisi ayrı terminal'de çalıştır
dotnet watch run --project src/backend/Services/Auth/Auth.Api
```

### Frontend Development

```bash
# Development mode
npm run dev

# Production build
npm run build
npm run start
```

## 🚦 Health Checks

Servis durumları kontrol edilebilir:

- http://localhost:5000/health (API Gateway)
- http://localhost:5001/health (Auth Service)
- http://localhost:5002/health (Catalog Service)
- http://localhost:5003/health (Logger Service)

## 📈 Versioning

- **Current Version**: v1.0.0
- **Branch Strategy**:
  - `dev` - Development branch
  - `prod/v1.0.0` - Production branch
  - Feature branches: `feature/feature-name`

## 🤝 Contributing

1. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
2. Değişikliklerinizi commit edin (`git commit -m 'Add some amazing feature'`)
3. Branch'inizi push edin (`git push origin feature/amazing-feature`)
4. Pull Request oluşturun

## 📄 License

Bu proje MIT lisansı altında lisanslanmıştır.

## 🆘 Troubleshooting

### Docker Issues

```bash
# Container'ları temizle
docker compose down -v
docker system prune -f

# Yeniden başlat
docker compose up --build
```

### Database Issues

```bash
# PostgreSQL container'ını yeniden başlat
docker compose restart postgres

# Volumes'ları temizle (VERİ KAYBI RİSKİ!)
docker compose down -v
```

### Migration Issues

```bash
# Migration scriptlerini tekrar çalıştır
setup-migrations.bat    # Windows
./setup-migrations.sh   # Linux/Mac

# Manuel migration (her servis için)
cd src/backend/Services/Auth/Auth.Api
dotnet ef migrations add InitialMigration --project ../Auth.Infrastructure
```

### Port Conflicts

Eğer portlar kullanımda ise, `docker-compose.yml` dosyasından port numaralarını değiştirin.

---

**Son Güncelleme**: 4 Eylül 2025  
**Version**: 1.0.0  
**Geliştirici**: Mini-Microservice Team
