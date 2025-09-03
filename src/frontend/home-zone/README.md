# Home Zone - Catalog Micro-Frontend

Next.js Multi-Zone mimarisi kullanılarak geliştirilmiş katalog mikro-frontend uygulaması.

## 🚀 Özellikler

### Frontend (Next.js)
- **Authentication**: JWT tabanlı kimlik doğrulama
- **Auto Refresh**: Refresh token ile otomatik oturum yenileme
- **Category Management**: Kategori bazlı ürün filtreleme
- **Product Catalog**: Ürün listesi ve detay sayfaları
- **Product Variants**: Ürün varyantları ve stok durumu
- **Search**: Ürün arama özelliği
- **Responsive Design**: TailwindCSS ile mobil uyumlu tasarım
- **Multi-Zone Ready**: Cart mikro-frontend'i için hazır yapı

### Backend API'ler
- **API Gateway**: YARP ile reverse proxy
- **Auth Service**: Identity tabanlı kullanıcı yönetimi
- **Catalog Service**: Kategori, ürün ve varyant yönetimi
- **Seed Data**: Demo veriler ile hazır test ortamı

## 🏗️ Proje Yapısı

```
kayra-export/
├── src/
│   ├── frontend/
│   │   └── home-zone/          # Home Zone Micro-Frontend (Port 3000)
│   │       ├── src/
│   │       │   ├── app/
│   │       │   │   ├── login/  # Login sayfası
│   │       │   │   ├── product/[id]/ # Ürün detay sayfası
│   │       │   │   └── page.tsx # Ana sayfa
│   │       │   ├── components/
│   │       │   │   ├── AuthGuard.tsx
│   │       │   │   ├── Header.tsx
│   │       │   │   ├── CategoryGrid.tsx
│   │       │   │   └── ProductGrid.tsx
│   │       │   ├── lib/
│   │       │   │   ├── api.ts   # API Client
│   │       │   │   ├── auth.ts  # Auth Service
│   │       │   │   └── catalog.ts # Catalog Service
│   │       │   └── providers/
│   │       │       └── QueryProvider.tsx
│   │       ├── Dockerfile
│   │       └── package.json
│   └── backend/
│       ├── ApiGateway/         # API Gateway (Port 8080)
│       └── Services/
│           ├── Auth/           # Auth Service (Port 5001)
│           │   └── Extensions/
│           │       └── SeedDataExtensions.cs
│           └── Catalog/        # Catalog Service (Port 5002)
│               └── Application/Extensions/
│                   └── SeedDataExtensions.cs
```

## 🛠️ Teknolojiler

### Frontend
- **Next.js 15** - React framework
- **TypeScript** - Tip güvenliği
- **TailwindCSS 4** - Styling
- **React Query** - Server state management
- **Axios** - HTTP client
- **Lucide React** - Icons
- **js-cookie** - Cookie management

### Backend
- **.NET 8/9** - Backend framework
- **Entity Framework Core** - ORM
- **ASP.NET Core Identity** - Authentication
- **YARP** - Reverse proxy
- **PostgreSQL/SQL Server** - Database

## 🚀 Kurulum ve Çalıştırma

### Frontend Kurulumu

```bash
cd src/frontend/home-zone
npm install
npm run dev
```

Frontend http://localhost:3000 adresinde çalışacaktır.

### Environment Variables

`.env.local` dosyası:
```env
NEXT_PUBLIC_API_GATEWAY_URL=http://localhost:8080
NEXT_PUBLIC_APP_URL=http://localhost:3000
NODE_ENV=development
```

### Backend Kurulumu

1. **API Gateway'i çalıştırın**:
```bash
cd src/backend/ApiGateway
dotnet run
```

2. **Auth Service'i çalıştırın**:
```bash
cd src/backend/Services/Auth/Auth.Api
dotnet run
```

3. **Catalog Service'i çalıştırın**:
```bash
cd src/backend/Services/Catalog/Catalog.Api
dotnet run
```

### Docker ile Çalıştırma

```bash
# Frontend
cd src/frontend/home-zone
docker build -t home-zone .
docker run -p 3000:3000 home-zone

# Docker Compose ile tüm servisler
docker-compose up
```

## 📱 Kullanım

### Demo Hesaplar

```
Admin:
Email: admin@example.com
Password: password123

Customer:
Email: john.doe@example.com
Password: password123

Manager:
Email: jane.smith@example.com
Password: password123
```

### Özellikler

1. **Login**: JWT tabanlı güvenli giriş
2. **Ana Sayfa**: Kategori ve ürün görüntüleme
3. **Kategori Filtreleme**: Kategoriye göre ürün filtreleme
4. **Ürün Arama**: Metin tabanlı ürün arama
5. **Ürün Detayı**: Varyantlar ve stok durumu
6. **Auto Logout**: Token süresi bitince otomatik çıkış
7. **Responsive Design**: Mobil ve desktop uyumlu

## 🔧 Geliştirme

### Yeni Özellik Ekleme

1. **Component oluşturma**:
```bash
# src/components/ klasörüne yeni component ekleyin
```

2. **API Service genişletme**:
```typescript
// src/lib/catalog.ts dosyasını güncelleyin
```

3. **Routing**:
```bash
# src/app/ klasörüne yeni sayfa ekleyin
```

### Code Style

- TypeScript strict mode kullanın
- ESLint kurallarına uyun
- Component'ları modüler tutun
- API call'ları service layer'da yapın

## 🔮 Gelecek Özellikler

### Cart Micro-Frontend Integration
- Port 3001'de Cart uygulaması
- Module Federation ile component paylaşımı
- Cross-app state management
- Custom events ile iletişim

### Planlanan Özellikler
- [ ] Shopping Cart functionality
- [ ] User profile management
- [ ] Order history
- [ ] Product reviews
- [ ] Wishlist
- [ ] Real-time notifications
- [ ] Advanced filtering
- [ ] Product recommendations

## 📚 Multi-Zone Mimari

Bu proje Next.js Multi-Zone mimarisi için hazırlanmıştır:

```
┌─────────────────┐    ┌─────────────────┐
│   Home Zone     │    │   Cart Zone     │
│  (Port 3000)    │    │  (Port 3001)    │
│                 │    │                 │
│ - Categories    │    │ - Cart Items    │
│ - Products      │    │ - Checkout      │
│ - Search        │    │ - Orders        │
└─────────────────┘    └─────────────────┘
         │                       │
         └───────────────────────┘
                     │
         ┌─────────────────────────┐
         │     API Gateway         │
         │     (Port 8080)         │
         │                         │
         │  ┌─────┐  ┌─────────┐   │
         │  │Auth │  │Catalog  │   │
         │  │5001 │  │  5002   │   │
         │  └─────┘  └─────────┘   │
         └─────────────────────────┘
```

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun
3. Commit edin
4. Push edin
5. Pull Request açın

## 📄 Lisans

MIT License
