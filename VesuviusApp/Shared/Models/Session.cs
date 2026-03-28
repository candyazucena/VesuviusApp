using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Session
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }
        public DateTime LoginDateTime { get; set; }
        public DateTime? LogoutDateTime { get; set; }
        public Users User { get; set; }
        public Guid UserId { get; set; }
    }
}
