using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cargarfilesapi.Models
{
    public class Images
    {
        [Key]
        public int Id { get; set; }
        public string? NombreImg { get; set; }
        public byte[]? Imagen { get; set; }

        [ForeignKey("Productos")]
        public int IdProducto { get; set; }
        //public Products? Productos { get; set; }
    }
}
