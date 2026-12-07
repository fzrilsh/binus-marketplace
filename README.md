# Binus Marketplace

Platform e-commerce berbasis ASP.NET Core .NET 8 dengan arsitektur Separation of Concerns yang memisahkan WebClient (Razor Pages, pure CSS, vanilla JS) dan Backend API (RESTful API `/api/v1/...`, Entity Framework Core, SQL Server).

## Struktur Folder

- `BinusMarketplace.sln`: File solution utama.
- `Frontend/`: Aplikasi WebClient (ASP.NET Core Razor Pages + proxy API, tanpa akses langsung ke database dan tanpa Bootstrap).
- `Backend/`: Aplikasi REST API (ASP.NET Core Web API + EF Core + JWT Authentication + upload media ke `wwwroot/uploads/`).
- `Database/QUERY CREATE TABLE N INSERT DATA.sql`: Script DDL pembuatan tabel dan DML seeding data awal.
- `ERD/`: Dokumen Entity Relationship Diagram (`ERD_BinusMarketplace.png` dan `ERD_BinusMarketplace.md`).

## Cara Menjalankan Lokal

### 1. Jalankan Database (SQL Server / Azure SQL Edge di Docker)

Untuk Mac Apple Silicon (ARM64):

```bash
docker run -d \
  --name binusmarketplace-sql \
  -e "ACCEPT_EULA=1" \
  -e "MSSQL_SA_PASSWORD=BinusMkt!Dev2026" \
  -e "MSSQL_PID=Developer" \
  -p 14331:1433 \
  -v binusmarketplace-sql-data:/var/opt/mssql \
  mcr.microsoft.com/azure-sql-edge:latest
```

Untuk x86_64 / Docker Desktop dengan Rosetta, dapat menggunakan `mcr.microsoft.com/mssql/server:2022-latest` dengan konfigurasi port dan password yang sama (`localhost,14331`, user `sa`, password `BinusMkt!Dev2026`).

### 2. Jalankan Backend API

```bash
dotnet run --project Backend/BinusMarketplace.Api.csproj --no-launch-profile
```

Backend akan otomatis menjalankan migrasi EF Core dan seeding data awal pada port `http://localhost:5283` (Swagger tersedia di `http://localhost:5283/swagger` pada mode Development).

### 3. Jalankan Frontend WebClient

```bash
dotnet run --project Frontend/BinusMarketplace.WebClient.csproj --no-launch-profile
```

Buka browser dan akses `http://localhost:5237`.

## Akun Dummy

| Username | Password | Nama |
| --- | --- | --- |
| `steven_alokie25` | `steven123` | Steven Alokie |
| `john_doe` | `johndoe123` | John Doe |
| `alex_b` | `alex123` | Alex B |
| `jane_s` | `jane123` | Jane S |
