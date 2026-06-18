using System.ComponentModel.DataAnnotations;
namespace T3_Suncion_Fabrizio.Models
{
    public class Libro
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El titulo es obligatorio")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "El autor es obligatorio")]
        public string Autor { get; set; }
        [Required(ErrorMessage = "El tema es obligatorio")]
        public string Tema { get; set; }
        [Required(ErrorMessage = "La editorial es obligatoria")]
        public string Editorial { get; set; }
        [Required(ErrorMessage = "El año de publicacion es obligatorio")]
        [Range(1900, 3000, ErrorMessage = "El año debe estar entre 1900 y 3000")]
        public int AnioPublicacion { get; set; }
        [Required(ErrorMessage = "Las paginas son obligatorias")]
        [Range(10, 1000, ErrorMessage = "Las paginas deben estar entre 10 y 1000")]
        public int Paginas { get; set;}
        [Required(ErrorMessage = "La categoria es obligatoria")]
        public string Categoria { get; set; }
        [Required(ErrorMessage = "El material es obligatorio")]
        public string Material { get; set; }
        [Required(ErrorMessage = "Las copias son obligatorias")]
        [Range(1, 20, ErrorMessage = "Las copias deben estar entre 1 y 20")]
        public int Copias { get; set;}
    }
}
