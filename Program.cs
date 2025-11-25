using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PublicHolidayTracker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var y23 = await Veri(2023);
            var y24 = await Veri(2024);
            var y25 = await Veri(2025);

            bool devam = true;
            while (devam)
            {
                Console.WriteLine("===== PublicHolidayTracker =====");
                Console.WriteLine("1. Tatil listesini göster (yıl seçmeli)");
                Console.WriteLine("2. Tarihe göre tatil ara (gg-aa formatı)");
                Console.WriteLine("3. İsme göre tatil ara");
                Console.WriteLine("4. Tüm tatilleri 3 yıl boyunca göster (2023–2025)");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");

                var s = Console.ReadLine();
                if (s == "1") Liste(y23, y24, y25);
                else if (s == "2") Tarih(y23, y24, y25);
                else if (s == "3") Isim(y23, y24, y25);
                else if (s == "4") Hepsi(y23, y24, y25);
                else if (s == "5") devam = false;
            }
        }

        static async Task<List<Holiday>> Veri(int yil)
        {
            try
            {
                var c = new HttpClient();
                var j = await c.GetStringAsync("https://date.nager.at/api/v3/PublicHolidays/" + yil + "/TR");
                return JsonSerializer.Deserialize<List<Holiday>>(j);
            }
            catch
            {
                return new List<Holiday>();
            }
        }

        static void Liste(List<Holiday> a, List<Holiday> b, List<Holiday> c)
        {
            Console.Write("Yıl: ");
            var y = Console.ReadLine();
            List<Holiday> l = null;
            if (y == "2023") l = a;
            else if (y == "2024") l = b;
            else if (y == "2025") l = c;

            if (l == null)
            {
                Console.WriteLine("Bulunamadı");
                return;
            }

            foreach (var h in l) Console.WriteLine(h.date + " - " + h.localName);
        }

        static void Tarih(List<Holiday> a, List<Holiday> b, List<Holiday> c)
        {
            Console.Write("Tarih (gg-aa): ");
            var t = Console.ReadLine();
            var p = t.Split('-');
            if (p.Length != 2)
            {
                Console.WriteLine("Bulunamadı");
                return;
            }

            var g = p[0];
            var ay = p[1];
            if (g.Length == 1) g = "0" + g;
            if (ay.Length == 1) ay = "0" + ay;

            var aranan = ay + "-" + g;
            var all = a.Concat(b).Concat(c).ToList();
            var f = all.Where(x => x.date.Length > 5 && x.date.Substring(5, 5) == aranan).ToList();

            if (f.Count == 0) Console.WriteLine("Bulunamadı");
            else foreach (var h in f) Console.WriteLine(h.date + " - " + h.localName);
        }

        static void Isim(List<Holiday> a, List<Holiday> b, List<Holiday> c)
        {
            Console.Write("İsim: ");
            var i = Console.ReadLine().ToLower();
            var all = a.Concat(b).Concat(c).ToList();

            var f = all.Where(x =>
                (x.localName != null && x.localName.ToLower().Contains(i)) ||
                (x.name != null && x.name.ToLower().Contains(i))
            ).ToList();

            if (f.Count == 0) Console.WriteLine("Bulunamadı");
            else foreach (var h in f) Console.WriteLine(h.date + " - " + h.localName);
        }

        static void Hepsi(List<Holiday> a, List<Holiday> b, List<Holiday> c)
        {
            Console.WriteLine("=== 2023 ===");
            foreach (var h in a) Console.WriteLine(h.date + " - " + h.localName);

            Console.WriteLine("=== 2024 ===");
            foreach (var h in b) Console.WriteLine(h.date + " - " + h.localName);

            Console.WriteLine("=== 2025 ===");
            foreach (var h in c) Console.WriteLine(h.date + " - " + h.localName);
        }
    }
}
