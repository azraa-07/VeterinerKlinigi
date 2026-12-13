# Veteriner Kliniği Yönetim Sistemi

BSM 211 Veritabanı Yönetim Sistemleri projesi. C# Windows Forms (.NET 8) ve PostgreSQL kullanır.

## Kurulum

1. PostgreSQL üzerinde `VeterinerKlinigi` adlı boş bir veritabanı oluşturun.
2. `Veritabani/VeterinerKlinigi.sql` dosyasını bu boş veritabanında bir kez tamamen çalıştırın. Mevcut dolu veritabanında tekrar çalıştırmayın.
3. Windows kullanıcı ortam değişkeni `VETERINER\_DB\_PASSWORD` değerini yerel PostgreSQL parolanız olarak ayarlayın. Parolayı depoya eklemeyin.
4. Visual Studio ile `VeterinerKlinigi/VeterinerKlinigi.sln` dosyasını açın, NuGet paketlerini geri yükleyin ve çalıştırın. .NET 8 Windows Desktop gerekir. Varsayılan bağlantı localhost:5432, postgres kullanıcısıdır.

Örnek veriler kurgusaldır. `diyagram` klasöründe ER modeli bulunur.

