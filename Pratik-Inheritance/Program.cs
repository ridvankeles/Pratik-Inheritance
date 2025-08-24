using System;

namespace OdevOrnek
{
    // Base sınıf
    class BaseKisi
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }

        // Ad ve Soyadı yazdıran metot
        public void BilgiYazdir()
        {
            Console.WriteLine($"Ad: {Ad}, Soyad: {Soyad}");
        }
    }

    // BaseKisi’den miras alan Ogrenci sınıfı
    class Ogrenci : BaseKisi
    {
        public int OgrenciNumarasi { get; set; }

        // Öğrenci bilgilerini yazdıran metot
        public void OgrenciBilgiYazdir()
        {
            // Base sınıf metodunu çağırıyoruz
            BilgiYazdir();
            Console.WriteLine($"Öğrenci Numarası: {OgrenciNumarasi}");
        }
    }

    // BaseKisi’den miras alan Ogretmen sınıfı
    class Ogretmen : BaseKisi
    {
        public decimal Maas { get; set; }

        // Öğretmen bilgilerini yazdıran metot
        public void OgretmenBilgiYazdir()
        {
            // Base sınıf metodunu çağırıyoruz
            BilgiYazdir();
            Console.WriteLine($"Maaş: {Maas} TL");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Öğrenci nesnesi
            Ogrenci ogrenci1 = new Ogrenci();
            ogrenci1.Ad = "Ali";
            ogrenci1.Soyad = "Yılmaz";
            ogrenci1.OgrenciNumarasi = 123;

            // Öğretmen nesnesi
            Ogretmen ogretmen1 = new Ogretmen();
            ogretmen1.Ad = "Ayşe";
            ogretmen1.Soyad = "Demir";
            ogretmen1.Maas = 25000;

            // Bilgileri ekrana yazdır
            Console.WriteLine("Öğrenci Bilgileri:");
            ogrenci1.OgrenciBilgiYazdir();

            Console.WriteLine("\nÖğretmen Bilgileri:");
            ogretmen1.OgretmenBilgiYazdir();

            Console.ReadLine();
        }
    }
}
