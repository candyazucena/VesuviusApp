using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record embarque
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public string NUM_EMBARQUE { get; set; }
        public string NUM_PL { get; set; }
        public Guid IDTransporte { get; set; }
        public Guid rowID_Tarima { get; set; }
        public string USUARIO_ID { get; set; }
        public DateTime FECHA_CREACION { get; set; }
        public char ESTADO { get; set; }
    }
}
