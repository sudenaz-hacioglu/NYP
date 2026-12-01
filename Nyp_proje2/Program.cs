using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvSistemi
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public abstract string DurumBilgisiGetir();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik = 50;

        public int Parlaklik
        {
            get => _parlaklik;
            set
            {
                if (value >= 1 && value <= 100)
                {
                    _parlaklik = value;
                    Console.WriteLine($"{Ad} parlaklığı %{_parlaklik} olarak ayarlandı.");
                }
                else
                {
                    Console.WriteLine("Geçersiz değer! Parlaklık 1-100 arasında olmalıdır. Mevcut değer korundu.");
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void Ayarla(int deger)
        {
            Parlaklik = deger;
        }

        public override string DurumBilgisiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Kimlik}] {Ad} (Lamba) - Durum: {durum} | Parlaklık: %{Parlaklik}";
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik = 24;

        public int HedefSicaklik
        {
            get => _hedefSicaklik;
            set
            {
                if (value >= 16 && value <= 30)
                {
                    _hedefSicaklik = value;
                    Console.WriteLine($"{Ad} hedef sıcaklığı {_hedefSicaklik} °C olarak ayarlandı.");
                }
                else
                {
                    Console.WriteLine("Geçersiz değer! Hedef sıcaklık 16-30 °C arasında olmalıdır. Mevcut değer korundu.");
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void Ayarla(int deger)
        {
            HedefSicaklik = deger;
        }

        public override string DurumBilgisiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Kimlik}] {Ad} (Klima) - Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override string DurumBilgisiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[{Kimlik}] {Ad} (Güvenlik Sistemi) - Durum: {durum}";
        }
    }

    class Program
    {
        static List<Cihaz> cihazlar = new List<Cihaz>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV SİSTEMİ ---");
                Console.WriteLine("1 - Cihaz Ekle");
                Console.WriteLine("2 - Cihazları Listele");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazEkle();
                        break;
                    case "2":
                        CihazlariListele();
                        break;
                    case "3":
                        CihazDurumDegistir(true);
                        break;
                    case "4":
                        CihazDurumDegistir(false);
                        break;
                    case "5":
                        CihazAyarla();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim yaptınız.");
                        break;
                }
            }
        }

        static void CihazEkle()
        {
            Console.WriteLine("Cihaz Türü Seçiniz: 1 - Lamba | 2 - Klima | 3 - Güvenlik Sistemi");
            Console.Write("Tür: ");
            string tur = Console.ReadLine();

            if (tur != "1" && tur != "2" && tur != "3")
            {
                Console.WriteLine("Geçersiz cihaz türü.");
                return;
            }

            Console.Write("Cihaz Kimliği (ID): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Kimlik sayısal bir değer olmalıdır.");
                return;
            }

            if (cihazlar.Any(c => c.Kimlik == kimlik))
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz zaten mevcut.");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();

            Cihaz yeniCihaz = tur switch
            {
                "1" => new Lamba(kimlik, ad),
                "2" => new Klima(kimlik, ad),
                "3" => new GuvenlikSistemi(kimlik, ad),
                _ => null
            };

            cihazlar.Add(yeniCihaz);
            Console.WriteLine($"{ad} sisteme kapalı olarak eklendi.");
        }

        static void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (var cihaz in cihazlar)
            {
                Console.WriteLine(cihaz.DurumBilgisiGetir());
            }
        }

        static void CihazDurumDegistir(bool acilsinMi)
        {
            Console.Write("İşlem yapılacak cihaz kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Geçersiz kimlik girişi.");
                return;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Cihaz bulunamadı.");
                return;
            }

            if (acilsinMi)
            {
                cihaz.Ac();
                Console.WriteLine($"{cihaz.Ad} açıldı.");
            }
            else
            {
                cihaz.Kapat();
                Console.WriteLine($"{cihaz.Ad} kapatıldı.");
            }
        }

        static void CihazAyarla()
        {
            Console.Write("Ayarlanacak cihaz kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Geçersiz kimlik girişi.");
                return;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Cihaz bulunamadı.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine("Bu cihaz ayarlanabilir değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine("Kapalı bir cihaz ayarlanamaz. Lütfen önce cihazı açınız.");
                return;
            }

            if (cihaz is Lamba)
            {
                Console.Write("Yeni parlaklık değeri (1-100): ");
            }
            else if (cihaz is Klima)
            {
                Console.Write("Yeni hedef sıcaklık değeri (16-30 °C): ");
            }

            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine("Geçersiz sayısal değer girildi. Mevcut ayar korundu.");
                return;
            }

            ayarlanabilirCihaz.Ayarla(yeniDeger);
        }
    }
}