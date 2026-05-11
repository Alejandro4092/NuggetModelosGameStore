namespace NuggetModelosGameStore.Models
{
    public class JuegoMejorValoradoDto
    {
        public int     Id           { get; set; }
        public string  Titulo       { get; set; } = string.Empty;
        public string  Genero       { get; set; } = string.Empty;
        public string  Plataforma   { get; set; } = string.Empty;
        public string? Img          { get; set; }
        public decimal Precio       { get; set; }
        public double  PromedioNota { get; set; }
        public int     TotalResenas { get; set; }
    }
}
