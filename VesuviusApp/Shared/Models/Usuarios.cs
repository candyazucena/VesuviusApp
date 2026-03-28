using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Usuarios
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]

        public Guid RowId { get; set; }
        [MaxLength(256)]
        [Required]

        public string Usuario_ID { get; set; }
        [MaxLength(25)]
        [Required]

        //public char IsAdmin { get; set; }
        public String IsAdmin { get; set; }
        //[MaxLength(1)]

        //public string Usuario_ID { get; set; }
        //[MaxLength(25)]
        //[Required]
        public string Nombre { get; set; }
        [MaxLength(50)]
        [Required]
        public string Password { get; set; }
        [MaxLength(28)]
        [Required]
        public int Privilegios { get; set; }
        public string Idioma { get; set; }
        public string Terminal_IP { get; set; }
        //public char Rol { get; set; }
        public string Rol { get; set; }
        [ForeignKey("Usuarios_Rol")]
        [MaxLength(1)]
        public DateTime Ult_Cambio_Pwd { get; set; }
        public int Cont_Pwd_Error { get; set; }
        public string RowId_Pwd_Hist { get; set; }
        public Boolean Bandera_Sol_Camb_Pwd { get; set; }
        [MaxLength(1)]
        //public char Estatus { get; set; } //Antes IsBlocked. A = Activo B = Bloqueado 
        public string Estatus { get; set; }
    }
}
