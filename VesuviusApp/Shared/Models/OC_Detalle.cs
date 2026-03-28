using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record OC_Detalle
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }

        //public virtual OC_Cab OC_Num { get; set; }
        //[ForeignKey("OC_Num")]
        [Key]
        public string OC_Num { get; set; }


        public string Linea_Num { get; set; }
        //public virtual Prod_Mstr Producto { get; set; }
        //[ForeignKey("Producto")]
        [Key]
        public string Producto { get; set; }

        public string Descripcion { get; set; }
        public string Extendido { get; set; }
        public int Qty_Orden { get; set; }
        public int Qty_Recibida { get; set; }
        public int Cajas { get; set; }
        public char Estado { get; set; }
        public string Comentarios { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
    }

}