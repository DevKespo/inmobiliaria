using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InmobiliariaWeb.Models
{
    public class Inmueble
    {
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Código")]
        public string Codigo { get; set; }
        
        public string Tipo { get; set; }
        public string Direccion { get; set; }
        public string Localidad { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = true)]
        public decimal Precio { get; set; }
        public string Moneda { get; set; } = "USD"; // USD or ARS
        public string Operacion { get; set; } // Venta / Alquiler
        
        public bool Disponible { get; set; } = true;

        public string? Observaciones { get; set; }
        public DateTime FechaAlta { get; set; } = DateTime.Now;

        public ICollection<ImagenInmueble>? Imagenes { get; set; }
        public virtual ICollection<InmuebleCliente>? Detalles { get; set; }
    }
}
