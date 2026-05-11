using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NuggetModelosGameStore.Models
{
    [Table("Usuarios_Security")]
    public class UsuarioSecurity
    {
        [Key]
        [Column("IDUSUARIO")]
        public int IdUsuario { get; set; }

        [Column("SALT")]
        public string Salt { get; set; } = string.Empty;

        [Column("PASS")]
        public byte[] Pass { get; set; } = Array.Empty<byte>();

        [Column("password")]
        public string? Password { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }
    }
}
