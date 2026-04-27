using System.ComponentModel.DataAnnotations;

namespace Parcial_1_Programacion_3.Models
{
    public class Productos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo NOMBRE obligatorio")]
        [Display(Name = "Nombre del producto")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo CATEGORIA obligatorio")]
        [Display(Name = "Categoria")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo PRECIO obligatorio")]
        [Range(0.1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        [Display(Name = "Precio del producto")]
        public int Precio { get; set; }

        [Required(ErrorMessage = "Campo MARCA obligatorio")]
        [Display(Name = "Marca")]
        public string Marca { get; set; } = string.Empty;


        [Display(Name = "Favorito")]
        public bool Favorito { get; set; }
    }
}
