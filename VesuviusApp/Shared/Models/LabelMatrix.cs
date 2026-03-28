using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record LabelMatrix
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }

        public string? Serial { get; set; }

        public string? Qr { get; set; }
        public string? Order { get; set; }
        public string? LotNumber { get; set; }
        public string? PartCount { get; set; }
        //06/04/2021 - Añadido llave foránea de estación que generó la etiqueta
        public Guid StationId { get; set; }
        public Station Station { get; set; }
        //09/04/2021 - Bryan - Inicio
        public DateTime CreationDate { get; set; }
        public Guid LastModifiedBy { get; set; }
        [ForeignKey("LastModifiedBy")]
        public virtual Users LastModifiedByUser { get; set; }
    }
}
