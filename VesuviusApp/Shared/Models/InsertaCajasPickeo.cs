namespace VesuviusApp.Shared.Models
{
    public class InsertaCajasPickeo
    {
        public int Opcion { get; set; }
        public string PL { get; set; }
        public string Linea { get; set; }
        public string Producto { get; set; }
        public string UbiOrig { get; set; }
        public string UbiReal { get; set; }
        public string LoteNitto { get; set; }
        public string LoteNDReal { get; set; }
        public string LoteProv { get; set; }
        public string LotePReal { get; set; }
        public int Cantidad { get; set; }
        public int CantReal { get; set; }
        public string Usuario { get; set; }
        public string Key { get; set; }
        public string TipoAfecta { get; set; }
        public string Stage { get; set; }
        public long Folio { get; set; }
        public string Cliente { get; set; }
    }
}
