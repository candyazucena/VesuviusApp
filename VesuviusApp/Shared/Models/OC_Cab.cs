using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record OC_Cab
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }

        [Key]
        public string OC_Num { get; set; }
        public string Vend_Num { get; set; }
        public string Vend_Name { get; set; }
        public string Comprador { get; set; }
        public short Prioridad { get; set; }
        public char Completa { get; set; }
        public char RMA { get; set; }
        public int Linea { get; set; }
        public int Unidades { get; set; }
        public string Recvd_Por { get; set; }
        public DateTime Fecha_Vencimiento { get; set; }
        public string Transportista { get; set; }
        public char Liberada { get; set; }
        public decimal Oc_Valor { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
        public short Cajas { get; set; }
        public short Pallets { get; set; }
        public char Estado { get; set; }
        public string Tipo_Orden { get; set; }

    }
}