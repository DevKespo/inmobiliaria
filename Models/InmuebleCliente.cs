namespace InmobiliariaWeb.Models
{
    public class InmuebleCliente
    {
        public int Id { get; set; }
        
        public int InmuebleId { get; set; }
        public Inmueble Inmueble { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public string Rol { get; set; } // Propietario, Vendedor, Inquilino, etc.
    }
}
