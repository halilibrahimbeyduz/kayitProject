using kayitProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace kayitProject.Controllers
{
    public class KayitController : Controller
    {
        private readonly KayitDataContext _context;

        public KayitController(KayitDataContext context)
        {
            _context = context;
        }

        // Kayıt Listesi
        public IActionResult Index(string sirala)
        {
            // Soyada göre ve diğer alanlara göre dinamik sıralama parametreleri
            ViewBag.AdSirala = String.IsNullOrEmpty(sirala) ? "soyad_asc" : (sirala == "soyad_asc" ? "soyad_desc" : "soyad_asc");
            ViewBag.TurSirala = sirala == "tur_asc" ? "tur_desc" : "tur_asc";
            ViewBag.TarihSirala = sirala == "tarih_asc" ? "tarih_desc" : "tarih_asc";

            var sorgu = _context.Kayitlar
                .Include(x => x.Tur)
                .Include(x => x.Oda)
                .AsQueryable();

            if (sirala == "soyad_asc")
            {
                var liste = sorgu.ToList();
                liste = liste.OrderBy(x => !string.IsNullOrEmpty(x.AdSoyad) ? x.AdSoyad.Split(' ').Last() : "").ToList();
                return View(liste);
            }
            else if (sirala == "soyad_desc")
            {
                var liste = sorgu.ToList();
                liste = liste.OrderByDescending(x => !string.IsNullOrEmpty(x.AdSoyad) ? x.AdSoyad.Split(' ').Last() : "").ToList();
                return View(liste);
            }
            else if (sirala == "tur_asc") sorgu = sorgu.OrderBy(x => x.Tur.TurAdi);
            else if (sirala == "tur_desc") sorgu = sorgu.OrderByDescending(x => x.Tur.TurAdi);
            else if (sirala == "tarih_asc") sorgu = sorgu.OrderBy(x => x.TurTarihi);
            else if (sirala == "tarih_desc") sorgu = sorgu.OrderByDescending(x => x.TurTarihi);
            else sorgu = sorgu.OrderBy(x => x.AdSoyad);

            return View(sorgu.ToList());
        }

        // 1. GET: Kayit/Edit/5 -> Düzenle butonuna basılınca form sayfasını açar
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Veri tabanından güncellenecek kaydı buluyoruz
            var kayit = _context.Kayitlar.FirstOrDefault(x => x.Id == id);

            if (kayit == null)
            {
                return NotFound();
            }

            // Tablo isimlerinizin doğrultusunda seçmeli listeleri hazırlıyoruz
            ViewBag.Turler = _context.Turlar.ToList();
            ViewBag.Odalar = _context.Odalar.ToList();
            // Sadece o yolcuyla aynı tura kayıtlı olan diğer yolcuları seçebilmek için listeliyoruz
            ViewBag.AyniTurdakiYolcular = _context.Kayitlar.Where(x => x.TurId == kayit.TurId).ToList();

            return View(kayit);
        }

        // 2. POST: Kayit/Edit/5 -> Formdaki "Güncelle" butonuna basılınca veri tabanını kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, kayitProject.Models.Kayit guncelKayit)
        {
            if (id != guncelKayit.Id)
            {
                return NotFound();
            }

            // .NET 10.0 nesne doğrulama engellerini tamamen kaldırıyoruz (Eski verilerin kalmaması için kritik satırlar)
            ModelState.Remove("Tur");
            ModelState.Remove("Oda");
            ModelState.Remove("OdaTipi"); // Validasyon takılmasını önlemek için eklendi

            if (ModelState.IsValid)
            {
                try
                {
                    var varOlanKayit = _context.Kayitlar.FirstOrDefault(x => x.Id == id);
                    if (varOlanKayit == null) return NotFound();

                    // Formdan gelen tüm ek alanlar mevcut yapınızı bozmadan eşleniyor
                    varOlanKayit.AdSoyad = guncelKayit.AdSoyad;
                    varOlanKayit.Telefon = guncelKayit.Telefon;
                    varOlanKayit.KayitIli = guncelKayit.KayitIli;
                    varOlanKayit.TurId = guncelKayit.TurId;
                    varOlanKayit.TurGun = guncelKayit.TurGun;
                    varOlanKayit.TurTarihi = guncelKayit.TurTarihi;
                    varOlanKayit.Fiyat = guncelKayit.Fiyat;
                    varOlanKayit.GrupHocasi = guncelKayit.GrupHocasi;
                    varOlanKayit.OdaTipi = guncelKayit.OdaTipi; // Web sitesinde görünmesi için eşitlendi
                    varOlanKayit.OdaId = guncelKayit.OdaId;

                    _context.Update(varOlanKayit);
                    _context.SaveChanges();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu.");
                }
            }

            // Eğer validasyon hatası varsa formu aynı verilerle yeniden doldurur
            ViewBag.Turler = _context.Turlar.ToList();
            ViewBag.Odalar = _context.Odalar.ToList();

            return View(guncelKayit);
        }

        // Yeni Kayıt Formu
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Turlar = _context.Turlar.ToList();
            //ViewBag.Odalar = _context.Odalar.ToList();

            var kayitlar = _context.Kayitlar
        .Include(x => x.Tur)
        .Include(x => x.Oda)
        .ToList();

            return View(new Kayit());
        }

        // Kaydet
        [HttpPost]
        public IActionResult Create(Kayit kayit)
        {
            ViewBag.Turlar = _context.Turlar.ToList();


            if (!ModelState.IsValid)
                return View(kayit);


            kayit.OdaId = null;


            _context.Kayitlar.Add(kayit);
            _context.SaveChanges();


            return RedirectToAction("Index");
        }

        // Detay
        public IActionResult Details(int id)
        {
            var kayit = _context.Kayitlar
                .Include(x => x.Tur)
                .Include(x => x.Oda)
                .FirstOrDefault(x => x.Id == id);

            if (kayit == null)
                return NotFound();

            return View(kayit);
        }

        // Sil
        public IActionResult Delete(int id)
        {
            var kayit = _context.Kayitlar.Find(id);

            if (kayit == null)
                return NotFound();

            _context.Kayitlar.Remove(kayit);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // filtreleme
        [HttpGet]
        public JsonResult GetOdalar(int turId)
        {
            var odalar = _context.Odalar
                .Where(x => x.TurId == turId)
                .Select(x => new
                {
                    x.Id,
                    x.OdaNo
                })
                .ToList();

            return Json(odalar);
        }

        // Odadaki yolcuyu çıkartıp bekleyenlere alan kesin çözüm metodu
        [HttpPost]
        [Route("Oda/YolcuKaldir")]
        public IActionResult YolcuKaldir(int kayitId, int odaId)
        {
            try
            {
                // Odadan çıkarılacak yolcuyu buluyoruz
                var kayit = _context.Kayitlar.FirstOrDefault(x => x.Id == kayitId);
                if (kayit == null)
                    return Json(new { basarili = false, mesaj = "Yolcu bulunamadı." });

                // Yolcunun oda bağını koparıyoruz (Bekleyen yolcu konumuna geçer)
                kayit.OdaId = null;
                _context.Update(kayit);
                _context.SaveChanges();

                // Güncel sayaçları hesaplamak için odayı tekrar yüklüyoruz
                var oda = _context.Odalar.Include(o => o.Kayitlar).FirstOrDefault(x => x.Id == odaId);
                int gercekKapasite = 2; // Varsayılan güvence
                int doluluk = 0;

                if (oda != null)
                {
                    gercekKapasite = oda.Kapasite > 0 ? oda.Kapasite : (oda.OdaTipi.Contains("2") ? 2 : (oda.OdaTipi.Contains("3") ? 3 : 4));
                    doluluk = oda.Kayitlar.Count;
                }

                // JavaScript tarafında sayfa yenilenmeden elemanların yer değiştirmesi için verileri dönüyoruz
                return Json(new
                {
                    basarili = true,
                    kayitId = kayit.Id,
                    adSoyad = kayit.AdSoyad,
                    telefon = kayit.Telefon,
                    odaId = odaId,
                    doluluk = doluluk,
                    kapasite = gercekKapasite,
                    bosYatak = gercekKapasite - doluluk
                });
            }
            catch (Exception ex)
            {
                return Json(new { basarili = false, mesaj = "Hata: " + ex.Message });
            }
        }
        // Tıklanan kaydın Pasaport durumunu anlık güncelleyen AJAX metodu
        [HttpPost]
        public IActionResult PasaportGuncelle(int id, bool teslimDurumu)
        {
            var kayit = _context.Kayitlar.FirstOrDefault(x => x.Id == id);
            if (kayit == null) return NotFound();

            kayit.PasaportTeslim = teslimDurumu;
            _context.Update(kayit);
            _context.SaveChanges();

            return Json(new { success = true });
        }

        // Tıklanan kaydın Harç Pulu durumunu anlık güncelleyen AJAX metodu
        [HttpPost]
        public IActionResult HarcPuluGuncelle(int id, bool pulDurumu)
        {
            var kayit = _context.Kayitlar.FirstOrDefault(x => x.Id == id);
            if (kayit == null) return NotFound();

            kayit.HarcPulu = pulDurumu;
            _context.Update(kayit);
            _context.SaveChanges();

            return Json(new { success = true });
        }
    }

}