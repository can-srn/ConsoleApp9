using System;
using System.Collections.Generic;

namespace ConsoleApp10
{
    internal class Program
    {
        static List<Kitap> kitaplar = new List<Kitap>();
        static List<Uye> uyeler = new List<Uye>();

        static void Main(string[] args)
        {
            int secim;

            do
            {
                Console.Clear();
                Console.WriteLine("===== KÜTÜPHANE SİSTEMİ =====");
                Console.WriteLine("1. Yeni Kitap Ekle");
                Console.WriteLine("2. Tüm Kitapları Listele");
                Console.WriteLine("3. Kitap Ara (Ada göre)");
                Console.WriteLine("4. Kitap Sil");
                Console.WriteLine("5. Üye Ekle");
                Console.WriteLine("6. Üyeleri Listele");
                Console.WriteLine("7. Kitap Ödünç Ver");
                Console.WriteLine("8. Kitap İade Al");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                secim = Convert.ToInt32(Console.ReadLine());

                switch (secim)
                {
                    case 1: KitapEkle(); break;
                    case 2: KitaplariListele(); break;
                    case 3: KitapAra(); break;
                    case 4: KitapSil(); break;
                    case 5: UyeEkle(); break;
                    case 6: UyeleriListele(); break;
                    case 7: KitapOduncVer(); break;
                    case 8: KitapIade(); break;
                }

                if (secim != 0)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basınız.");
                    Console.ReadKey();
                }

            } while (secim != 0);
        }

        static void KitapEkle()
        {
            Console.Write("ISBN: ");
            string isbn = Console.ReadLine();

            Console.Write("Kitap Adı: ");
            string ad = Console.ReadLine();

            Console.Write("Yazar: ");
            string yazar = Console.ReadLine();

            kitaplar.Add(new Kitap
            {
                ISBN = isbn,
                Ad = ad,
                Yazar = yazar,
                OduncteMi = false
            });

            Console.WriteLine("Kitap eklendi.");
        }

        static void KitaplariListele()
        {
            foreach (Kitap k in kitaplar)
            {
                Console.WriteLine($"{k.ISBN} - {k.Ad} - {k.Yazar} - {(k.OduncteMi ? "Ödünçte" : "Müsait")}");
            }
        }

        static void KitapAra()
        {
            Console.Write("Aranacak kitap adı: ");
            string aranan = Console.ReadLine().ToLower();

            foreach (Kitap k in kitaplar)
            {
                if (k.Ad.ToLower().Contains(aranan))
                {
                    Console.WriteLine($"{k.ISBN} - {k.Ad} - {k.Yazar}");
                }
            }
        }

        static void KitapSil()
        {
            Console.Write("Silinecek ISBN: ");
            string isbn = Console.ReadLine();

            for (int i = 0; i < kitaplar.Count; i++)
            {
                if (kitaplar[i].ISBN == isbn)
                {
                    if (kitaplar[i].OduncteMi)
                    {
                        Console.WriteLine("Kitap ödünçteyken silinemez.");
                        return;
                    }

                    kitaplar.RemoveAt(i);
                    Console.WriteLine("Kitap silindi.");
                    return;
                }
            }

            Console.WriteLine("Kitap bulunamadı.");
        }

        static void UyeEkle()
        {
            Console.Write("Üye No: ");
            int no = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ad Soyad: ");
            string ad = Console.ReadLine();

            uyeler.Add(new Uye
            {
                UyeNo = no,
                AdSoyad = ad
            });

            Console.WriteLine("Üye eklendi.");
        }

        static void UyeleriListele()
        {
            foreach (Uye u in uyeler)
            {
                Console.WriteLine($"{u.UyeNo} - {u.AdSoyad}");
            }
        }

        static void KitapOduncVer()
        {
            Console.Write("Üye No: ");
            int uyeNo = Convert.ToInt32(Console.ReadLine());

            Uye uye = null;

            foreach (Uye u in uyeler)
            {
                if (u.UyeNo == uyeNo)
                {
                    uye = u;
                    break;
                }
            }

            if (uye == null)
            {
                Console.WriteLine("Üye bulunamadı.");
                return;
            }

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine();

            Kitap kitap = null;

            foreach (Kitap k in kitaplar)
            {
                if (k.ISBN == isbn)
                {
                    kitap = k;
                    break;
                }
            }

            if (kitap == null)
            {
                Console.WriteLine("Kitap bulunamadı.");
                return;
            }

            if (kitap.OduncteMi)
            {
                Console.WriteLine("Kitap zaten ödünçte.");
                return;
            }

            kitap.OduncteMi = true;
            uye.AldigiKitaplar.Add(kitap);

            Console.WriteLine("Kitap ödünç verildi.");
        }

        static void KitapIade()
        {
            Console.Write("Üye No: ");
            int uyeNo = Convert.ToInt32(Console.ReadLine());

            Uye uye = null;

            foreach (Uye u in uyeler)
            {
                if (u.UyeNo == uyeNo)
                {
                    uye = u;
                    break;
                }
            }

            if (uye == null)
            {
                Console.WriteLine("Üye bulunamadı.");
                return;
            }

            Console.Write("İade edilecek ISBN: ");
            string isbn = Console.ReadLine();

            Kitap kitap = null;

            foreach (Kitap k in uye.AldigiKitaplar)
            {
                if (k.ISBN == isbn)
                {
                    kitap = k;
                    break;
                }
            }

            if (kitap == null)
            {
                Console.WriteLine("Bu kitap bu üyede yok.");
                return;
            }

            kitap.OduncteMi = false;
            uye.AldigiKitaplar.Remove(kitap);

            Console.WriteLine("Kitap iade alındı.");
        }
    }

    class Kitap
    {
        public string ISBN;
        public string Ad;
        public string Yazar;
        public bool OduncteMi;
    }

    class Uye
    {
        public int UyeNo;
        public string AdSoyad;
        public List<Kitap> AldigiKitaplar = new List<Kitap>();
    }
}
