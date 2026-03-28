using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Inv_Prod_Cajas
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public string OC_Num { get; set; }
        public string Linea_Num { get; set; }        
        public string Ubi { get; set; }       
        public string Producto { get; set; }
        public string Lote_ND { get; set; }
        public string Lote_Prov { get; set; }
        public int Cantidad { get; set; }
        public string Estado_Calidad { get; set; }
        public string Usuario_ID { get; set; }
        public DateTime Fecha_Fabricacion { get; set; }
        public DateTime Fecha_Expiracion { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public string RowID_INV { get; set; }
        public string RowID_PL { get; set; }
        public string Usuario_ID_PL { get; set; }
    }
}