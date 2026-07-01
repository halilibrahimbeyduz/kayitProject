using System.ComponentModel.DataAnnotations;

namespace kayitProject.Models
{
    public class Tur
    {
        public int Id { get; set; }

        [Required]
        public string TurAdi { get; set; } = "";

        public DateTime TurTarihi { get; set; }

        public ICollection<Odalama> Odalar { get; set; } = new List<Odalama>();

        public ICollection<Kayit> Kayitlar { get; set; } = new List<Kayit>();
    }
}
