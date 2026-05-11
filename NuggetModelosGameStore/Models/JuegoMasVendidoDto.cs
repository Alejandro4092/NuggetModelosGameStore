namespace NuggetModelosGameStore.Models
{
    public class JuegoMasVendidoDto
    {
        public int     Id            { get; set; }
        public string  Titulo        { get; set; } = string.Empty;
        public string  Genero        { get; set; } = string.Empty;
        public string  Plataforma    { get; set; } = string.Empty;
        public string? Img           { get; set; }
        public decimal Precio        { get; set; }
        public int     Stock         { get; set; }
        public int     TotalVentas   { get; set; }
        public decimal TotalIngresos { get; set; }
    }
}
