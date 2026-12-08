using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvHafta3
{
    // 1. Bildirim Soyutlaması ve Konsol Implementasyonu
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // 2. Ayarlanabilir Cihazlar İçin Arayüz
    public interface IAyarlanabilir
    {
        bool Ayarla(int deger, out string bildirimMesaji);
    }

    // 3. Cihaz Hiyerarşisi (Bildirim servisinden tamamen bağımsız)
    public abstract class Cihaz
    {
        public int Id { get; }
        public string Ad { get; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int id, string ad)
        {
            Id = id;
            Ad = ad;
            AcikMi = false;
        }

        public virtual void Ac()
        {
            AcikMi = true;
        }

        public virtual void Kapat()
        {
            AcikMi = false;
        }

        public abstract string DurumBilgisiGetir();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; } = 100;

        public Lamba(int id, string ad) : base(id, ad) { }

        public bool Ayarla(int deger, out string bildirimMesaji)
        {
            if (deger < 0 || deger > 100)
            {
                bildirimMesaji = string.Empty;
                return false;
            }

            Parlaklik = deger;
            bildirimMesaji = $"{Ad} parlakligi %{Parlaklik} olarak ayarlandi.";
            return true;
        }

        public override string DurumBilgisiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Id}] {Ad} (Lamba) - Durum: {durum} | Parlaklık: %{Parlaklik}";
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int Sicaklik { get; private set; } = 24;

        public Klima(int id, string ad) : base(id, ad) { }

        public bool Ayarla(int deger, out string bildirimMesaji)
        {
            if (deger < 16 || deger > 30)
            {
                bildirimMesaji = string.Empty;
                return false;
            }

            Sicaklik = deger;
            bildirimMesaji = $"{Ad} {Sicaklik} dereceye ayarlandi.";
            return true;
        }

        public override string DurumBilgisiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Id}] {Ad} (Klima) - Durum: {durum} | Sıcaklık: {Sicaklik}°C";
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int id, string ad) : base(id, ad) { }

        public override string DurumBilgisiGetir()
        {
            string durum = AcikMi ? "Aktif" : "Devre Dışı";
            return $"[{Id}] {Ad} (Güvenlik Sistemi) - Durum: {durum}";
        }
    }

    // 4. Cihaz Yönetimi ve Bildirim Tetikleme Sınıfı
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _cihazlar = new List<Cihaz>();
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (yeniCihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz bilgisi.");
                return;
            }

            if (CihazBul(yeniCihaz.Id) != null)
            {
                Console.WriteLine($"Hata: {yeniCihaz.Id} ID'sine sahip bir cihaz zaten mevcut.");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public Cihaz? CihazBul(int id)
        {
            return _cihazlar.FirstOrDefault(c => c.Id == id);
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
            foreach (var cihaz in _cihazlar)
            {
                Console.WriteLine(cihaz.DurumBilgisiGetir());
            }
        }

        public void CihazAc(int id)
        {
            var cihaz = CihazBul(id);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen ID'ye sahip cihaz bulunamadı.");
                return;
            }

            if (cihaz.AcikMi)
            {
                Console.WriteLine($"Bilgi: {cihaz.Ad} zaten açık durumda.");
                return;
            }

            cihaz.Ac();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
        }

        public void CihazKapat(int id)
        {
            var cihaz = CihazBul(id);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen ID'ye sahip cihaz bulunamadı.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Bilgi: {cihaz.Ad} zaten kapalı durumda.");
                return;
            }

            cihaz.Kapat();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
        }

        public void CihazAyarla(int id, int deger)
        {
            var cihaz = CihazBul(id);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen ID'ye sahip cihaz bulunamadı.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine($"Hata: {cihaz.Ad} ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!ayarlanabilirCihaz.Ayarla(deger, out string bildirimMesaji))
            {
                Console.WriteLine("Hata: Girilen ayar değeri geçerli aralıkta değil (Lamba: 0-100, Klima: 16-30).");
                return;
            }

            _bildirimServisi.BildirimGonder(bildirimMesaji);
        }
    }

    // 5. Ana Program ve Kullanıcı Menüsü
    internal class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            // Başlangıç örnek cihazları
            yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"));
            yonetici.CihazEkle(new Klima(2, "Salon Klimasi"));
            yonetici.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

            bool devam = true;
            while (devam)
            {
                Console.WriteLine("\n=== AKILLI EV SİMÜLATÖRÜ (3. HAFTA) ===");
                Console.WriteLine("1. Cihaz Ekle");
                Console.WriteLine("2. Cihazları Listele");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        YeniCihazEkleMenusu(yonetici);
                        break;
                    case "2":
                        yonetici.CihazlariListele();
                        break;
                    case "3":
                        if (IdOku(out int acilacakId))
                            yonetici.CihazAc(acilacakId);
                        break;
                    case "4":
                        if (IdOku(out int kapatilacakId))
                            yonetici.CihazKapat(kapatilacakId);
                        break;
                    case "5":
                        if (IdOku(out int ayarlanacakId))
                        {
                            Console.Write("Yeni ayar değerini girin: ");
                            if (int.TryParse(Console.ReadLine(), out int deger))
                                yonetici.CihazAyarla(ayarlanacakId, deger);
                            else
                                Console.WriteLine("Hata: Geçerli bir sayısal değer girmelisiniz.");
                        }
                        break;
                    case "0":
                        devam = false;
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyin.");
                        break;
                }
            }
        }

        static bool IdOku(out int id)
        {
            Console.Write("Cihaz ID'sini girin: ");
            if (int.TryParse(Console.ReadLine(), out id))
                return true;

            Console.WriteLine("Hata: Geçerli bir sayısal ID girmelisiniz.");
            return false;
        }

        static void YeniCihazEkleMenusu(CihazYoneticisi yonetici)
        {
            Console.Write("Cihaz Türü (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
            string? tur = Console.ReadLine();

            if (!IdOku(out int id)) return;

            Console.Write("Cihaz Adı: ");
            string? ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş olamaz.");
                return;
            }

            switch (tur)
            {
                case "1":
                    yonetici.CihazEkle(new Lamba(id, ad));
                    break;
                case "2":
                    yonetici.CihazEkle(new Klima(id, ad));
                    break;
                case "3":
                    yonetici.CihazEkle(new GuvenlikSistemi(id, ad));
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz cihaz türü.");
                    break;
            }
        }
    }
}