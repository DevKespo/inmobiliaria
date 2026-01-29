namespace InmobiliariaWeb.Models
{
    public class ImagenInmueble
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public string Ruta { get; set; }
        
        public Inmueble? Inmueble { get; set; }
    }
}
