using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Scale
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }
        public bool IsServerSide { get; set; }
        public string PortName { get; set; } = "COM1";
        //public decimal ReadFactor { get; set; } = 0.001M;
        public bool IsBlocked { get; set; }
        [Column(TypeName = "float")]
        public float LastMeasuredMass { get; set; }
    }
}