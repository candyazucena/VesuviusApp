using System;

namespace VesuviusApp.Shared.Models
{
    public partial record Cons_Inv_Prod_Cajas
    {
        //public bool IsChecked { get; set; }
        public string Linea_Num { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public string Lote_ND { get; set; }
        public string Lote_Prov { get; set; }
        public DateTime Fecha_Fabricacion { get; set; }
        public DateTime Fecha_Expiracion { get; set; }
        //new SqlDateTime(insertaCajas.FechaExp).ToSqlString(), SqlDbType=SqlDbType.SmallDateTime
        public DateTime Fecha_Creacion { get; set; }
        public string Estado_Calidad { get; set; }
    }
}