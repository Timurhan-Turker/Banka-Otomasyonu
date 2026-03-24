using System.IO;
using System.Collections;
using System;
using System.Collections.Generic;

namespace BankaOtomasyonu
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Musteri> musteriler = new List<Musteri>();
            string dosyaYolu = "banka_verileri.txt";

            // --- 1. AŞAMA: SİSTEM AÇILIRKEN VERİLERİ YÜKLEME (LOAD) ---
            if (File.Exists(dosyaYolu))
            {
                try
                {
                    string[] okunanSatirlar = File.ReadAllLines(dosyaYolu);
                    foreach (string satir in okunanSatirlar)
                    {
                        string[] parcalar = satir.Split('|');
                        // Eğer doğru formatta 3 parçaya bölündüyse (Ad, Şifre, Bakiye)
                        if (parcalar.Length == 3)
                        {
                            string ad = parcalar[0];
                            string sifre = parcalar[1];
                            double bakiye = Convert.ToDouble(parcalar[2]);
                            
                            musteriler.Add(new Musteri(ad, sifre, bakiye));
                        }
                    }
                    Console.WriteLine("📂 Banka veritabanı başarıyla yüklendi!\n");
                }
                catch (Exception)
                {
                    Console.WriteLine("❌ Veritabanı okunurken bir hata oluştu!");
                }
            }
            else
            {
                Console.WriteLine("ℹ️ Veritabanı bulunamadı. Yeni ve boş bir sistem başlatılıyor...\n");
            }

            // --- 2. AŞAMA: ANA MENÜ (Kayıt / Giriş) ---
            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== GÜVEN BANKASINA HOŞ GELDİNİZ ===");
                    Console.WriteLine("1- Giriş Yap | 2- Yeni Hesap Aç | 3- Bankadan Ayrıl (KAYDET)");
                    Console.Write("Seçiminiz: ");
                    int anaSecim = Convert.ToInt32(Console.ReadLine());

                    if (anaSecim == 2) // YENİ HESAP
                    {
                        Console.WriteLine("\n--- YENİ HESAP OLUŞTURMA ---");
                        Console.Write("Belirlediğiniz Kullanıcı Adı: ");
                        string yeniAd = Console.ReadLine() ?? "";
                        
                        Console.Write("Belirlediğiniz Şifre: ");
                        string yeniSifre = Console.ReadLine() ?? "";
                        
                        musteriler.Add(new Musteri(yeniAd, yeniSifre, 0));
                        Console.WriteLine("✅ Hesabınız başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.");
                    }
                    else if (anaSecim == 1) // GİRİŞ YAP
                    {
                        Console.WriteLine("\n--- SİSTEME GİRİŞ ---");
                        Console.Write("Kullanıcı Adınız: ");
                        string girisIsim = Console.ReadLine() ?? "";

                        Console.Write("Şifrenizi Giriniz: ");
                        string parola = Console.ReadLine() ?? "";

                        Musteri? aktifMusteri = null;

                        foreach (Musteri musteri in musteriler)
                        {
                            // Ad küçük/büyük harf duyarsız, şifre duyarlı!
                            if (girisIsim.ToLower() == musteri.Ad.ToLower() && parola == musteri.Sifre)
                            {
                                aktifMusteri = musteri;
                                break;
                            }
                        }
                        
                        if (aktifMusteri != null)
                        {
                            Console.WriteLine($"\n✅ Giriş Başarılı! Hoş Geldin, {aktifMusteri.Ad}!");
                            
                            // --- 3. AŞAMA: BANKA İŞLEMLERİ MENÜSÜ ---
                            while (true)
                            {
                                try
                                {
                                    Console.WriteLine("\n------------------------------------------------");
                                    Console.WriteLine("1- PARA ÇEKME | 2- PARA YATIRMA | 3- BAKİYE SORGULAMA | 4- HESAPTAN ÇIKIŞ");
                                    Console.Write("Lütfen İşlem Seçiniz: ");
                                    int islemSecim = Convert.ToInt32(Console.ReadLine());
                                    
                                    if (islemSecim == 1)
                                    {
                                        Console.Write("Çekmek İstediğiniz Tutar: ");
                                        double cekim = Convert.ToDouble(Console.ReadLine());
                                        if (cekim > aktifMusteri.Bakiye)
                                        {
                                            Console.WriteLine("❌ Bakiyeniz Yetersiz!");
                                        }
                                        else
                                        {
                                            aktifMusteri.Bakiye -= cekim;
                                            Console.WriteLine($"✅ İşlem Başarılı! Kalan Bakiyeniz: {aktifMusteri.Bakiye} TL");
                                        }
                                    }
                                    else if (islemSecim == 2)
                                    {
                                        Console.Write("Yatırmak İstediğiniz Tutar: ");
                                        double tutar = Convert.ToDouble(Console.ReadLine());
                                        aktifMusteri.Bakiye += tutar;
                                        Console.WriteLine($"✅ Hesabınıza {tutar} TL eklendi. Yeni Bakiye: {aktifMusteri.Bakiye} TL");
                                    }
                                    else if (islemSecim == 3)
                                    {
                                        Console.WriteLine($"💰 Güncel Bakiyeniz: {aktifMusteri.Bakiye} TL");
                                    }
                                    else if (islemSecim == 4)
                                    {
                                        Console.WriteLine("💳 Hesabınızdan güvenle çıkış yapıldı. Ana menüye dönülüyor...");
                                        break; 
                                    }
                                    else
                                    {
                                        Console.WriteLine("❌ Geçersiz bir işlem seçtiniz!");
                                    }
                                }
                                catch(FormatException)
                                {
                                    Console.WriteLine("❌ Lütfen Sadece Rakam Giriniz!");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("❌ Hatalı Kullanıcı Adı veya Şifre! Lütfen tekrar deneyin.\n");
                        }
                    }
                    else if (anaSecim == 3) // SİSTEMDEN ÇIKIŞ VE KAYDETME
                    {
                        // --- 4. AŞAMA: VERİLERİ DOSYAYA YAZDIRMA (SAVE) ---
                        Console.WriteLine("\n💾 Veriler veritabanına güvenle kaydediliyor...");
                        
                        List<string> kaydedilecekSatirlar = new List<string>();
                        foreach (Musteri musteri in musteriler)
                        {
                            // Arada boşluk OLMADAN birleştiriyoruz
                            string formatliYazi = $"{musteri.Ad}|{musteri.Sifre}|{musteri.Bakiye}";
                            kaydedilecekSatirlar.Add(formatliYazi);
                        }
                        
                        File.WriteAllLines(dosyaYolu, kaydedilecekSatirlar);
                        
                        Console.WriteLine("✅ Tüm veriler kaydedildi. Bankamızı tercih ettiğiniz için teşekkürler. İyi günler!");
                        break; 
                    }
                    else
                    {
                         Console.WriteLine("❌ Lütfen 1, 2 veya 3 seçiniz.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("❌ Lütfen Sadece Rakam Giriniz!");
                }
            }
        }
        
        public class Musteri
        {
            public string Ad { get; set; } = "";
            public string Sifre { get; set;} = "";
            public double Bakiye {get; set;}
            
            public Musteri(string ad, string sifre, double bakiye)
            {
                Ad = ad;
                Sifre = sifre;
                Bakiye = bakiye;
            }
        }
    }
}