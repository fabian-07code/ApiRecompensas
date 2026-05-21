namespace ApiRecompensas.Models
{
    public class Recompensa
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int CostoPuntos { get; set; }
        public int Stock { get; set; }
    }
}