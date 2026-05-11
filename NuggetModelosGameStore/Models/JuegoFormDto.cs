namespace NuggetModelosGameStore.Models
{
    public class JuegoFormDto
    {
        public int     Id          { get; set; }   // 0 para crear, >0 para editar
        public string  Titulo      { get; set; } = string.Empty;
        public string  Descripcion { get; set; } = string.Empty;
        public decimal Precio      { get; set; }
        public int     Stock       { get; set; }
        public string  Genero      { get; set; } = string.Empty;
        public string  Plataforma  { get; set; } = string.Empty;
        public string? Img         { get; set; }
        public bool    Activo      { get; set; }
    }
}
