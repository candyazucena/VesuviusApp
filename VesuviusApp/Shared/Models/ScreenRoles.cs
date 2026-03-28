using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record ScreenRoles
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }

        public Guid RolesId { get; set; }
        [ForeignKey("RolesId")]
        public virtual Roles Roles { get; set; }

        public Guid ScreenId { get; set; }
        [ForeignKey("ScreenId")]
        public virtual Screen Screen { get; set; }


    }
}
