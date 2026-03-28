using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Users
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid Id { get; set; }
        [MaxLength(256)]
        [Required]
        public string UserName { get; set; }
        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; }
        [MaxLength(100)]
        [Required]
        public string LastName { get; set; }
        [MaxLength(256)]
        [DataType(DataType.EmailAddress)]
        [Required]
        public string Email { get; set; }
        [Required]
        public string CurrentPassword { get; set; }
        public Guid Roles { get; set; }
        [ForeignKey("Roles")]
        public Roles Role { get; set; }
        public string? PhotoURL { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastChanged { get; set; }
        public bool IsActive { get; set; }
        public Guid? LastModifiedBy { get; set; }
        [ForeignKey("LastModifiedBy")]
        public virtual Users? LastModifiedByUser { get; set; }
        public DateTime LastPasswordChange { get; set; }
        public short FailedLoginAttempts { get; set; }
        public bool IsBlocked { get; set; }        
    }
}
