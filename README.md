# CargoTracking API

## Kurulum

Gerekenler: .NET 10 SDK ve SQL Server LocalDB (Visual Studio ile gelir).

### 1. JWT anahtarını ekle

Anahtar depoda tutulmaz. Her geliştirici kendi bilgisayarında bir kez üretir. PowerShell'de, `CargoTracking` proje klasöründe:

```powershell
$b = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($b))
```

Anahtar en az 32 karakter olmalıdır. Eksik ya da kısaysa uygulama açılışta hata verip durur. `appsettings.json` içindeki `Jwt:Key` boş kalmalıdır.

User-secrets yalnızca `Development` ortamında okunur. Sunucuda anahtarı `Jwt__Key` ortam değişkeniyle ver.

### 2. Veritabanını güncelle

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef database update
```

Visual Studio'da Package Manager Console'dan `Update-Database` da aynı işi yapar.

### 3. Çalıştır

```powershell
dotnet run --launch-profile https
```

## Kayıt ve giriş

| İstek | Gövde | Yanıt |
|---|---|---|
| `POST /api/auth/register` | `username`, `email`, `password` (en az 8 karakter) | 201, aynı e-posta veya kullanıcı adı varsa 409 |
| `POST /api/auth/login` | `email`, `password` | 200 ve `token`, bilgiler yanlışsa 401 |

Giriş isteyen endpoint'lere token'ı `Authorization: Bearer <token>` başlığıyla gönder. Token 60 dakika geçerlidir (`Jwt:ExpiryInMinutes`). Örnek istekler `CargoTracking/CargoTracking.http` dosyasındadır.

## Gönderiler

| İstek | Kim kullanabilir | Yanıt |
|---|---|---|
| `POST /api/shipments` | Giriş yapmış her kullanıcı | 201 ve takip numarası |
| `GET /api/shipments/{trackingNumber}` | Herkes | 200, gönderi yoksa 404 |
| `POST /api/shipments/{trackingNumber}/movements` | `Admin` | 200, gönderi teslim edilmişse 409 |

Hareket durumları: `InTransit`, `AtBranch` (`branchId` zorunlu), `OutForDelivery`, `Delivered`.

Gönderi oluşturmak için `Cities` tablosunda çıkış ve varış şehirleri kayıtlı olmalıdır.
