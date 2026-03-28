using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Lectura_QR
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Identificador { get; set; }
        public string RFB { get; set; }
        public string Secuencia { get; set; }
        public string Standard_Pack { get; set; }
        public string Usuario { get; set; }

        public DateTime Fecha_Creacion { get; set; }
        public string Caja_Verificada { get; set; }
        public int Num_Tarima { get; set; }
    }
}