using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace VesuviusApp.Shared.Models
{
    public partial record Pick_List_Line
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public string SO_Num { get; set; }
        public string SO_Line_Num { get; set; }
        [Key]
        public string PL_Num { get; set; }
        [Key]
        public string PL_Linea_Num { get; set; }
        public string Producto { get; set; }
        public string Lote1 { get; set; }
        public string Lote2 { get; set; }
        public string Descripcion { get; set; }
        public int Qty_Orden { get; set; }
        public string Ubi { get; set; }
        public int Qty_Pickeada { get; set; }
        public int Cajas { get; set; }
        public char Estado { get; set; }
        public string Comentarios { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
        public string Usuario_ID { get; set; }
        public string Ubi_Real { get; set; }
    }
}