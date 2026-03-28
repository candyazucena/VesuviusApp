using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Inv_Prod
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public string Ubi { get; set; }
        public string Producto { get; set; }
        public string Extendido { get; set; }
        public int Cantidad { get; set; }
        public string Lote1 { get; set; }
        public string Lote2 { get; set; }
        public DateTime Fecha_Fabricacion { get; set; }
        public DateTime Fecha_Expiracion { get; set; }
        public string Estado_Calidad { get; set; }
        public int Cantidad_Reservada { get; set; }
        public string Usuario_ID { get; set; }
        public string OC_Num { get; set; }
        public string Linea_Num { get; set; }
        public string Almacen { get; set; }
        public string Comentario { get; set; }
        public char Reservado { get; set; }
        public string De_Ubi { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
        public int Cantidad_Analisis { get; set; }
    }
}
