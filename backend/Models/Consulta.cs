namespace backend.Models
{
    public class Consulta
    {
        public int Id { get; set; }
        public string Observaciones { get; set; }
        public string Diagnostico { get; set; }
        public int CitaId { get; set; }
    }
}