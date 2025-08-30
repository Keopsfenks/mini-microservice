# Kayra Export - Microservices with YARP API Gateway

Bu proje, YARP API Gateway kullanarak mikroservis mimarisi ile geliştirilmiş bir .NET 8 uygulamasıdır.

## Proje Yapısı

- **ApiGateway**: YARP ile yapılandırılmış API Gateway
- **Catalog.Api**: Katalog servisi
- **Auth.Api**: Kimlik doğrulama servisi  
- **Logger.Api**: Loglama servisi

## Docker ile Çalıştırma

### Gereksinimler
- Docker Desktop
- Docker Compose

### Çalıştırma Adımları

1. Projeyi klonlayın:
```bash
git clone <repository-url>
cd kayra-export
```

2. Docker Compose ile tüm servisleri başlatın:
```bash
docker-compose up --build
```

3. Servislerin çalıştığını kontrol edin:
- API Gateway: http://localhost:5000
- Catalog API: http://localhost:5001
- Auth API: http://localhost:5002
- Logger API: http://localhost:5003

### API Gateway Üzerinden Erişim

API Gateway üzerinden mikroservislere erişim:
- Catalog API: http://localhost:5000/api/catalog
- Auth API: http://localhost:5000/api/auth
- Logger API: http://localhost:5000/api/logger

### Test Endpoints

Her servisin health check endpoint'i:
- http://localhost:5000/api/catalog/health
- http://localhost:5000/api/auth/health
- http://localhost:5000/api/logger/health

### Servisleri Durdurma

```bash
docker-compose down
```

## Geliştirme

### Yerel Geliştirme
Her servisi ayrı ayrı çalıştırmak için:
```bash
# Catalog API
cd src/backend/Services/Catalog/Catalog.Api
dotnet run

# Auth API
cd src/backend/Services/Auth/Auth.Api
dotnet run

# Logger API
cd src/backend/Services/Logger/Logger.Api
dotnet run

# API Gateway
cd src/backend/ApiGateway
dotnet run
```
