using System.ComponentModel.DataAnnotations;

namespace InmobiliariaWeb.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Documento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        // Tipo removed as it is now in the relationship (Rol)
        public string? Observaciones { get; set; }

        public string? ImagenNombre { get; set; }
        
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public Microsoft.AspNetCore.Http.IFormFile? ImagenFile { get; set; }

        public virtual ICollection<InmuebleCliente>? Detalles { get; set; }
    }
}
