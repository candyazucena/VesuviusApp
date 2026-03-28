using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Screen
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]

        public Guid Id { get; set; }

        public string ScreenName { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastChanged { get; set; }
        public Guid LastModifiedBy { get; set; }
        [ForeignKey("LastModifiedBy")]
        public virtual Users LastModifiedByUser { get; set; }

        public string Module { get; set; }
    }
}

