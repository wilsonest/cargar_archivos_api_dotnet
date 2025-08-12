using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cargarfilesapi.Models
{
    public class Users
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string? Nombre { get; set; }

        [StringLength(50)]
        public string? Apellido { get; set; }

        [StringLength(50)]
        public string? Correo { get; set; }

        [StringLength(100)]
        public string? Clave { get; set; }

        [ForeignKey("Roles")]
        public int? Idrol { get; set; }
    }
}
