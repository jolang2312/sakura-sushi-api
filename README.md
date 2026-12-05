# Sakura Sushi API

REST API pemesanan restoran Sakura Sushi berbasis ASP.NET Core 8 & EF Core dengan manajemen meja, keranjang belanja, pesanan, dan autentikasi JWT.

## Fitur Utama
- **Autentikasi & Role User:** Login pengguna dengan JWT token berbasis klaim peran.
- **Menu, Keranjang & Meja:** Pengelolaan item menu, kategori, status meja, dan CartItem.
- **Pesanan & Transaksi:** Pemrosesan order pelanggan hingga pencatatan transaksi.

## Tech Stack
- **Bahasa & Framework:** C#, ASP.NET Core 8 Web API
- **Database / Backend:** SQL Server, Entity Framework Core (SakuraSushiContext)
- **Autentikasi & Tools:** JWT Bearer Authentication, Swashbuckle Swagger UI

## Struktur Projek
```text
SushiAPI/
├── Controllers/                # AuthController, ItemsController, TransactionController
├── Models/                     # CartItem, Category, Item, Order, OrderItem, Table, Transaction, User, SakuraSushiContext
├── appsettings.json            # Konfigurasi aplikasi
└── Program.cs                  # Konfigurasi JWT & Swagger
```

## Cara Menjalankan / Build
1. Pastikan **.NET SDK** dan **SQL Server** sudah terpasang di sistem Anda.
2. Sesuaikan konfigurasi connection string dan JWT secret key (ganti placeholder `YOUR_CONNECTION_STRING` / `YOUR_JWT_SECRET_KEY` di `appsettings.json`, `Program.cs`, atau `DbContext`).
3. Jalankan perintah berikut di direktori projek:
   ```bash
   dotnet restore
   dotnet run
   ```
4. Buka Swagger UI melalui browser pada alamat `https://localhost:<port>/swagger` untuk menguji endpoint API.
