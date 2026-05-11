namespace NuggetModelosGameStore.Models
{
    public class UsuarioRankingDto
    {
        public int     IdUsuario    { get; set; }
        public string  Nombre       { get; set; } = string.Empty;
        public string  Email        { get; set; } = string.Empty;
        public string? Imagen       { get; set; }
        public int     TotalCompras { get; set; }
    }
}
