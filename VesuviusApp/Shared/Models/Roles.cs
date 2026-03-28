using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Roles
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }
        public string RoleName { get; set; }
        public string RoleDescription { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastChanged { get; set; }
        public bool IsActive { get; set; }
        public Guid LastModifiedBy { get; set; }
        [ForeignKey("LastModifiedBy")]
        public virtual Users LastModifiedByUser { get; set; }
        public ICollection<ScreenRoles>? screenRoles { get; set; }
    }
}
