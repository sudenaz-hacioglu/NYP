# Akıllı Ev Cihaz Yönetimi (Final Sürüm)

Nesne Yönelimli Programlama (NYP) dersi kapsamında haftalar içinde geliştirilip birleştirilmiş, C# konsol tabanlı akıllı ev cihaz yönetim sistemidir.

## Özellikler

* **Cihaz Yönetimi:** Sisteme yeni cihaz (Lamba, Klima, Güvenlik Sistemi) ekleme, kayıtlı cihazları listeleme, açma ve kapatma.
* **Cihaz Ayarları:** Ayarlanabilir cihazlar (`IAyarlanabilir`) için durum kontrolü ve sınır denetimi:
  * **Lamba:** Parlaklık ayarı (%1 – %100).
  * **Klima:** Hedef sıcaklık ayarı (16 °C – 30 °C).
  * *Not: Kapalı durumdaki cihazların ayarları güvenlik gereği değiştirilemez.*
* **Otomasyon Senaryoları (`ISenaryo`):**
  * **Evden Çıkış Senaryosu:** Tüm lamba ve klimaları kapatır, güvenlik sistemini aktif hale getirir.
  * **Gece Senaryosu:** Lambaları kapatır, klimayı açıp sıcaklığını 22 °C'ye ayarlar ve güvenlik sistemini devreye alır.
* **Bildirim ve Kalıcı Kayıt (Loglama):** Yapılan her işlem anlık olarak konsolda `[BİLDİRİM]` etiketiyle gösterilir ve tarih/saat damgasıyla `islem_gecmisi.txt` dosyasına kaydedilir.

## Kullanılan NYP (OOP) Prensipleri ve Mimari

| Yapı / Sınıf | Tür | Görevi |
| :--- | :--- | :--- |
| `Cihaz` | `abstract class` | Tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve temel metotlarını (`Ac`, `Kapat`, `BilgileriGoster`) barındırır. |
| `Lamba`, `Klima`, `GuvenlikSistemi` | `class` | `Cihaz` sınıfından kalıtım alır ve çok biçimlilik (Polymorphism) ile kendi bilgi çıktılarını özelleştirir. |
| `IAyarlanabilir` | `interface` | Değer ayarı yapılabilen cihazlara (`Lamba`, `Klima`) ortak bir `Ayarla(int deger)` arayüzü kazandırır. |
| `ISenaryo` | `interface` | Farklı otomasyon senaryolarının (`EvdenCikisSenaryosu`, `GeceSenaryosu`) standart bir yapıda çalıştırılmasını sağlar. |
| `IBildirimServisi` | `interface` | Bildirim mekanizmasını ana iş mantığından ayırır (`KonsolBildirimServisi`). |
| `DosyaKayitServisi` | `class` | İşlem geçmişini `islem_gecmisi.txt` dosyasına yazar ve dosyadan okur. |
| `CihazYoneticisi` | `class` | Cihaz listesini, bildirimleri, senaryoları ve dosya kayıtlarını merkezi olarak yönetir. |

## Kurulum ve Çalıştırma

1. Projeyi Visual Studio (veya .NET SDK yüklü herhangi bir ortam) ile açın.
2. `Program.cs` dosyasını derleyip çalıştırın (`F5` veya `dotnet run`).
3. Uygulama açıldığında varsayılan olarak 3 cihaz tanımlı gelir:
   * **ID: 1** – Salon Lambası (Kapalı, Parlaklık: %50)
   * **ID: 2** – Salon Kliması (Kapalı, Hedef Sıcaklık: 24 °C)
   * **ID: 3** – Güvenlik Sistemi (Kapalı)

## Uygulama Ekran Görüntüleri
