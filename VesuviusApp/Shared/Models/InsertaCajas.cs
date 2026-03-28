namespace VesuviusApp.Shared.Models
{
    public class InsertaCajas
    {
        public string orden { get; set; }
        public string ubicacion { get; set; }
        public string Producto { get; set; }
        public string Lote { get; set; }
        public string LoteProv { get; set; }
        public int Cantidad { get; set; }
        //public DateTime FechaExp { get; set; }
        public string FechaExp { get; set; }
        public string Usuario { get; set; }
        public long folio { get; set; }
        public string KeysCajas { get; set; }
        public string Cliente { get; set; }
    }
}
