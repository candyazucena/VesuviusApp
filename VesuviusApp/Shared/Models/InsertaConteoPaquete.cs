namespace VesuviusApp.Shared.Models
{
    public class InsertaConteoPaquete
    {
        public int ConteoID { get; set; }
        public string Ubicacion { get; set; }
        public string Producto { get; set; }
        public string Lote { get; set; }
        public int Cantidad { get; set; }
        public string Usuario { get; set; }
        public int Tipo { get; set; }
    }
}