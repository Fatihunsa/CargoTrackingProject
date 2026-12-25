# CargoTracking API

## Kurulum

Gerekenler: .NET 10 SDK ve SQL Server LocalDB (Visual Studio ile gelir).

### Çalıştır

`CargoTracking.slnx` dosyasını Visual Studio'da aç ve F5'e bas. `Development` ortamında uygulama açılırken:

- `CargoTrackingDb2` veritabanını oluşturur ve eksik migration'ları uygular.
- Geçerli bir JWT anahtarı yoksa geçici bir anahtar üretir. Uygulama yeniden başlayınca eski token'lar geçersiz olur, yeniden giriş yapılır.
- Tarayıcıda Swagger test sayfasını (`/swagger`) açar.

Giriş isteyen endpoint'leri Swagger'da denemek için: `register` ile kaydol, `login` yanıtındaki `token` değerini kopyala, sayfanın üstündeki **Authorize** düğmesine yapıştır.

### Kalıcı JWT anahtarı (isteğe bağlı)

Anahtar depoda tutulmaz, `appsettings.json` içindeki `Jwt:Key` boş kalmalıdır. PowerShell'de, `CargoTracking` proje klasöründe:

```powershell
$b = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($b))
```

Sunucuda anahtarı `Jwt__Key` ortam değişkeniyle ver (en az 32 karakter), yoksa uygulama açılmaz. Migration'lar da sunucuda otomatik uygulanmaz.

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
