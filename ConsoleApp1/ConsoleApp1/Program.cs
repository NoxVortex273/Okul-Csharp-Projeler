using System;

namespace SayiTahminOyunu
{
    class Program
    {
        static void Main(string[] args)
        {
            // Rastgele sayı üreticiyi başlat ve 1-100 arasında bir sayı tut
            Random rastgele = new Random();
            int hedefSayi = rastgele.Next(1, 101);

            int tahmin = 0;
            int denemeSayisi = 0;

            Console.WriteLine("=== SAYI TAHMİN OYUNUNA HOŞ GELDİNİZ ===");
            Console.WriteLine("1 ile 100 arasında bir sayı tuttum. Tahmin edebilir misin?");
            Console.WriteLine("--------------------------------------------------");

            // Kullanıcı doğru tahmin edene kadar döngü çalışır
            while (tahmin != hedefSayi)
            {
                Console.Write("Tahmininiz: ");
                string giris = Console.ReadLine();

                // Girişin geçerli bir sayı olup olmadığını kontrol et
                if (!int.TryParse(giris, out tahmin))
                {
                    Console.WriteLine("Lütfen geçerli bir tam sayı girin!");
                    continue;
                }

                denemeSayisi++; // Her geçerli tahminde deneme sayısını artır

                // İpuçlarını ver
                if (tahmin < hedefSayi)
                {
                    Console.WriteLine("Daha BÜYÜK bir sayı giriniz. ⬆️");
                }
                else if (tahmin > hedefSayi)
                {
                    Console.WriteLine("Daha KÜÇÜK bir sayı giriniz. ⬇️");
                }
                else
                {
                    Console.WriteLine("\n🎉 Tebrikler! Doğru tahmin.");
                    Console.WriteLine($"{denemeSayisi}. denemede sayıyı buldunuz.");
                }
                Console.WriteLine("--------------------------------------------------");
            }

            Console.WriteLine("Oyun bitti. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
