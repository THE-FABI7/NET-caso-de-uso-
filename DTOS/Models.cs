using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.DTOS
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        [Required]
    public string? Nombre { get; set; }
    }

    public class Producto
    {
        [Key]
        public int Id { get; set; }
        [Required]
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    [Required]
    [Precision(18,2)]
    public decimal Precio { get; set; }
        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
    }
}
