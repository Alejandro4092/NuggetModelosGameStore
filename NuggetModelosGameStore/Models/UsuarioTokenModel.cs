namespace NuggetModelosGameStore.Models
{

    public class UsuarioTokenModel
    {
        public int    IdUsuario { get; set; }
        public string Nombre    { get; set; } = string.Empty;
        public string Email     { get; set; } = string.Empty;
        public int    RolId     { get; set; }
    }
}
