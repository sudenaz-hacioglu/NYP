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
<img width="1680" height="821" alt="NYP_final6" src="https://github.com/user-attachments/assets/0c91869c-22e5-4442-8cc5-3bf8b61712a9" />
<img width="1767" height="836" alt="NYP_final5" src="https://github.com/user-attachments/assets/9bbeeb9f-4685-4c0e-b7f4-06b97474afc4" />
<img width="1917" height="927" alt="NYP_final4" src="https://github.com/user-attachments/assets/4e662af8-f71c-4930-b6f2-0d999232d7d4" />
<img width="1527" height="776" alt="NYP_final3" src="https://github.com/user-attachments/assets/c1a61fab-8c76-4076-93c4-8935ba5a9440" />
<img width="1917" height="902" alt="NYP_final2" src="https://github.com/user-attachments/assets/5b9f8f66-2e3c-4ca8-9521-a01283944b85" />
<img width="1880" height="876" alt="NYP_final1" src="https://github.com/user-attachments/assets/d64c650d-3a05-4b10-b108-4fa895996a05" />
<img width="1902" height="981" alt="NYP_final" src="https://github.com/user-attachments/assets/9058457d-b021-4d39-8e95-adcd991a08b8" />
