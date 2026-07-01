using kayitProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace kayitProject.Controllers
{
    public class OdaController:Controller
    {
        private readonly KayitDataContext _context;

        public OdaController(KayitDataContext context)
        {
            _context = context;
        }

        public IActionResult Index(string turAdi)
        {
            var turlar = _context.Turlar

                .Include(x => x.Kayitlar)

                .Include(x => x.Odalar)
                .ThenInclude(x => x.Kayitlar)

                .Where(x => x.TurAdi == turAdi)

                .AsNoTracking()

                .ToList();

            return View(turlar);
        }

        public IActionResult Create()
        {

            ViewBag.Odalar = _context.Odalar.ToList();

            return View();

        }
        [HttpPost]
        public IActionResult Create(Kayit kayit)
        {

            if (ModelState.IsValid)
            {

                _context.Kayitlar.Add(kayit);

                _context.SaveChanges();


                return RedirectToAction("Index");

            }


            ViewBag.Odalar = _context.Odalar.ToList();


            return View(kayit);

        }
        //        Bu metot;

        //        Turu getiriyor
        //Turun odalarını getiriyor
        //Odalardaki kişileri getiriyor
        //Ayrıca turun bütün kayıtlarını getiriyor.
        public IActionResult OdaDurumlari()
        {
            var turlar = _context.Turlar

                .Include(x => x.Kayitlar)

                .Include(x => x.Odalar)
                .ThenInclude(x => x.Kayitlar)

                .OrderBy(x => x.TurTarihi)

                .AsNoTracking()

                .ToList();

            return View(turlar);
        }
        public IActionResult RoomingList(int turId)
        {
            var odalar = _context.Odalar
                .Include(x => x.Kayitlar)
                .Where(x => x.TurId == turId)
                .OrderBy(x => x.OdaNo)
                .ToList();

            return View(odalar);
        }

        public IActionResult TopluOdaOlustur()
        {
            ViewBag.Turlar = _context.Turlar.ToList();

            return View();
        }
        [HttpPost]
        public IActionResult TopluOdaOlustur(
    int turId,
    int odaSayisi,
    int kapasite,
    string odaTipi)
        {
            if (string.IsNullOrEmpty(odaTipi))
            {
                ModelState.AddModelError("OdaTipi", "Lütfen oda tipi seçiniz.");
                ViewBag.Turlar = _context.Turlar.ToList();
                return View();
            }

            var tur = _context.Turlar.FirstOrDefault(x => x.Id == turId);

            if (tur == null)
                return RedirectToAction(nameof(Index));

            string prefix = tur.TurAdi.Substring(0, 1).ToUpper();

            // Oda tipine göre gerçek kapasiteyi belirle
            int gercekKapasite = odaTipi switch
            {
                "2 Kişilik" => 2,
                "3 Kişilik" => 3,
                "4 Kişilik" => 4,
                _ => kapasite
            };

            // Aynı turdaki mevcut oda sayısı
            var mevcutOdaSayisi = _context.Odalar.Count(x => x.TurId == turId);

            for (int i = 1; i <= odaSayisi; i++)
            {
                int yeniOdaNo = 100 + mevcutOdaSayisi + i;

                var oda = new Odalama
                {
                    OdaNo = $"{prefix}{yeniOdaNo}",
                    OdaTipi = odaTipi,
                    Kapasite = gercekKapasite,
                    TurId = turId,
                    Kayitlar = new List<Kayit>()
                };

                _context.Odalar.Add(oda);
            }

            _context.SaveChanges();

            _context.ChangeTracker.Clear();

            return RedirectToAction(nameof(Index));
        }

        // güncelleme
        public IActionResult Edit(int id)
        {
            var oda = _context.Odalar.Find(id);

            if (oda == null)
                return NotFound();

            ViewBag.Turlar = _context.Turlar.ToList();

            return View(oda);
        }

        [HttpPost]
        public IActionResult Edit(Odalama oda)
        {
            _context.Odalar.Update(oda);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // silme
        public IActionResult Delete(int id)
        {
            var oda = _context.Odalar
                .Include(x => x.Kayitlar)
                .FirstOrDefault(x => x.Id == id);

            if (oda == null)
                return NotFound();

            if (oda.Kayitlar.Any())
            {
                TempData["Hata"] =
                    "Bu odada yolcular bulunduğu için silinemez.";

                return RedirectToAction(nameof(Index));
            }

            _context.Odalar.Remove(oda);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult YolcuEkle(int odaId)
        {
            var oda = _context.Odalar
                .Include(x => x.Tur)
                .FirstOrDefault(x => x.Id == odaId);
            if (oda == null)
                return NotFound();

            var bekleyenler = _context.Kayitlar
                .Where(x => x.TurId == oda.TurId && x.OdaId == null)
                .ToList();
            ViewBag.Oda = oda;
            return View(bekleyenler);
        }
        [HttpPost]
        public IActionResult YolcuEkle(int kayitId, int odaId)
        {
            var kayit = _context.Kayitlar
                .FirstOrDefault(x => x.Id == kayitId);

            if (kayit == null)
                return NotFound();

            kayit.OdaId = odaId;

            _context.SaveChanges();

            return RedirectToAction(nameof(OdaDurumlari));
        }
        [HttpPost]
        public IActionResult DirektYerlestir(int kayitId, int odaId)
        {
            var kayit = _context.Kayitlar
                .FirstOrDefault(x => x.Id == kayitId);

            if (kayit == null)
                return NotFound();

            kayit.OdaId = odaId;

            _context.SaveChanges();

            return RedirectToAction(nameof(OdaTurSec));
        }


        public IActionResult TurSec()
        {
            var turlar = _context.Turlar.ToList();
            return View(turlar);
        }

        public IActionResult KisiYerlestir(int kayitId)
        {
            var kayit = _context.Kayitlar
                .Include(x=>x.Tur)
                .FirstOrDefault(x=>x.Id == kayitId);

            if(kayit == null)
                return NotFound() ;

            var odalar = _context.Odalar
                .Where(x => x.TurId == kayit.TurId)
                .ToList();
            ViewBag.Odalar = odalar;
            return View(kayit);

        }

        [HttpPost]
        public IActionResult KisiYerlestir(
            int kayitId,
             int odaId)
        {
            var kayit = _context.Kayitlar
                .FirstOrDefault(x => x.Id == kayitId);

            if (kayit == null)
                return NotFound();

            kayit.OdaId = odaId;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult OdaTurSec()
        {
            var oda = _context.Turlar.ToList();
                
            return View(oda);
        }

        public IActionResult BekleyenYolcular()
        {

            var yolcular = _context.Kayitlar
                .Include(x => x.Tur)
                .Where(x => x.OdaId == null)
                .ToList();


            return View(yolcular);

        }

        [HttpPost]
        [Route("Oda/AjaxYerlestir")] // JavaScript'teki /Oda/AjaxYerlestir rotasının çalışmasını sağlar
        public IActionResult AjaxYerlestir(int kayitId, int odaId)
        {
            var kayit = _context.Kayitlar
                .FirstOrDefault(x => x.Id == kayitId);

            if (kayit == null)
            {
                return Json(new
                {
                    basarili = false,
                    mesaj = "Yolcu bulunamadı."
                });
            }

            var oda = _context.Odalar
                .Include(x => x.Kayitlar)
                .FirstOrDefault(x => x.Id == odaId);

            if (oda == null)
            {
                return Json(new
                {
                    basarili = false,
                    mesaj = "Oda bulunamadı."
                });
            }

            // GÜVENCE ALANI: Yeni odaların kapasitesi 0 gelirse oda tipine bakarak otomatik hesaplıyoruz
            // Böylece 'Oda dolu' uyarısı fırlatarak kilitlenme yaşatmaz.
            int gercekKapasite = oda.Kapasite > 0 ? oda.Kapasite : (oda.OdaTipi.Contains("2") ? 2 : (oda.OdaTipi.Contains("3") ? 3 : 4));

            if (oda.Kayitlar.Count >= gercekKapasite)
            {
                return Json(new
                {
                    basarili = false,
                    mesaj = "Oda dolu."
                });
            }

            kayit.OdaId = odaId;

            _context.SaveChanges();

            oda = _context.Odalar
                .Include(x => x.Kayitlar)
                .First(x => x.Id == odaId);

            return Json(new
            {
                basarili = true,

                kayitId = kayit.Id,

                adSoyad = kayit.AdSoyad,

                odaId = oda.Id,

                doluluk = oda.Kayitlar.Count,

                kapasite = gercekKapasite, // Güvenceli kapasite JavaScript'e gönderiliyor

                bosYatak = gercekKapasite - oda.Kayitlar.Count // Güvenceli boş yatak hesabı yapılıyor
            });
        }

        [HttpPost]
        public IActionResult OdaNotKaydet(int odaId, string aciklama)
        {
            var oda = _context.Odalar.FirstOrDefault(x => x.Id == odaId);

            if (oda == null)
            {
                return Json(new
                {
                    basarili = false,
                    mesaj = "Oda bulunamadı."
                });
            }

            oda.Aciklama = aciklama;

            _context.SaveChanges();

            return Json(new
            {
                basarili = true,
                mesaj = "Not kaydedildi."
            });
        }
    }


}
