using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PastelcaseApp. Models
{
    [Table("pastel")]
    public class Pastel {
        [Key]
        [Column("id_pastel")]
        public int idPastel {get; set;}

        [Column("nombre")]
        public required string Nombre { get; set;}

        [Column("descripcion")]
        public required string Descripcion { get; set;}

        [Column("precio")]
        public required string Precio { get; set;}

    }
}