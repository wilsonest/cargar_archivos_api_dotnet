using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cargarfilesapi.Models
{
    public class Products
    {
        [Key]
        public int IdProducto { get; set; }
        [StringLength(50)]
        public string? Nombre { get; set; }
        [StringLength(100)]
        public string? Descripcion { get; set; }

        [ForeignKey("Usuarios")]
        public int Id { get; set; }
    }
}
