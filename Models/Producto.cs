using System.ComponentModel.DataAnnotations;

namespace Diseno_web.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Range(1, 10000, ErrorMessage = "El precio debe ser mayor que 0")]
        public decimal Precio { get; set; }
    }
}
