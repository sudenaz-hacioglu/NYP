NYP - 3. Hafta

Hafta Hakkında

Bu hafta C# ile cihaz yönetimi ve bildirim servisi üzerine çalışmalar yapılmıştır.

Tasarım Soruları

1. CihazYoneticisi neden oluşturuldu?

Cihazlarla ilgili işlemleri tek bir sınıfta toplamak, kod tekrarını önlemek ve yönetimi kolaylaştırmak amacıyla oluşturulmuştur.

2. CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?

Sınıflar arasındaki bağımlılığı azaltmak ve gevşek bağlılık sağlamak amacıyla doğrudan bağlantı kurulmamıştır. Böylece bildirim servisi değiştirildiğinde CihazYoneticisi’nin değiştirilmesine gerek kalmaz.

3. Bildirim servisi neden constructor üzerinden verilmektedir?

Bağımlılık enjeksiyonu (Dependency Injection) kullanılarak farklı bildirim servislerinin kolayca kullanılabilmesi ve kodun test edilebilirliğinin artırılması amaçlanmıştır.

Kullanılan SOLID Prensipleri

* SRP (Tek Sorumluluk Prensibi): Her sınıfın tek bir sorumluluğa sahip olmasını sağlar.
* OCP (Açık/Kapalı Prensibi): Mevcut kodu değiştirmeden yeni özellikler eklenmesini sağlar.
* LSP (Liskov Yerine Geçme Prensibi): Alt sınıfların üst sınıfların yerine sorunsuz kullanılmasını sağlar.
* ISP (Arayüz Ayrımı Prensibi): Gereksiz metotların sınıflara uygulanmasını önler.
* DIP (Bağımlılıkların Tersine Çevrilmesi Prensibi): Sınıfların somut sınıflar yerine soyutlamalara bağlı olmasını sağlar.

Kullanılan Teknolojiler

* C#
* Visual Studio

Amaç

Nesne yönelimli programlama prensiplerini uygulamak, sınıflar arasındaki bağımlılıkları azaltmak ve daha düzenli, geliştirilebilir bir yazılım yapısı oluşturmaktır.
