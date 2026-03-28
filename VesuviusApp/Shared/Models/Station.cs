using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Station
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }
        //public string IpAddress { get; set; }
        public string Name { get; set; }
        public virtual Printer Printer { get; set; }
        public Guid PrinterId { get; set; }
        public virtual Scale Scale { get; set; }
        public Guid ScaleId { get; set; }

        //09/04/2021 - Bryan - Inicio
        public DateTime CreationDate { get; set; }
        public DateTime LastChanged { get; set; }
        public bool IsActive { get; set; }
        public Guid LastModifiedBy { get; set; }
        [ForeignKey("LastModifiedBy")]
        public virtual Users LastModifiedByUser { get; set; }
        //Fin
    }
}
