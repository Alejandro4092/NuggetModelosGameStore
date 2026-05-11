using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NuggetModelosGameStore.Models
{
    [Table("V_USUARIOS_LOGIN")]
    public class UsuarioLogin
    {
        [Key]
        [Column("IDUSUARIO")]
        public int IdUsuario { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; } = string.Empty;

        [Column("EMAIL")]
        public string Email { get; set; } = string.Empty;

        [Column("IMAGEN")]
        public string? Imagen { get; set; }

        [Column("RolId")]
        public int RolId { get; set; }

        [Column("SALT")]
        public string Salt { get; set; } = string.Empty;

        [Column("PASS")]
        public byte[] Pass { get; set; } = Array.Empty<byte>();

        [Column("PASSWORD")]
        public string? Password { get; set; }
    }
}
