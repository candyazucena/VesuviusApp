using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Pick_List
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public string SO_Num { get; set; }
        [Key]
        public string PL_Num { get; set; }
        public int Prioridad { get; set; }
        public char Completa { get; set; }
        public int Lineas { get; set; }
        public int Unidades { get; set; }
        public int Cajas { get; set; }
        public int Pallets { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public string Usuario_ID { get; set; }
    }
}
