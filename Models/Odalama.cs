using System.ComponentModel.DataAnnotations;

namespace kayitProject.Models
{
    public class Odalama
    {
        public int Id { get; set; }

        [Required]
        public string OdaNo { get; set; } = "";
        public string OdaTipi { get; set; } = "";

        public int Kapasite { get; set; }

        public int TurId { get; set; }
        public string? Aciklama { get; set; }

        public Tur? Tur { get; set; }

        public ICollection<Kayit> Kayitlar { get; set; } = new List<Kayit>();
    }
}
