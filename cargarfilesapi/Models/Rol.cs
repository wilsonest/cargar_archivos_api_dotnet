using System.ComponentModel.DataAnnotations;

namespace cargarfilesapi.Models
{
    public class Rol
    {

        [Key]
        public int IdRol { get; set; }
        public string? RolesUsers { get; set; }
        
        //public int Administrador { get; set; } = 1;
        //public int Empleado { get; set; } = 2;
        
    }
}
