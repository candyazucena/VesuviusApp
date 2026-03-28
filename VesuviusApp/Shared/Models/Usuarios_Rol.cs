using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Usuarios_Rol
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public char Rol { get; set; }
        public string NOMBRE_ROL { get; set; }
        public int INTENTOS_MAX_BLOQ { get; set; }
        public int DIAS_CAMBIO_PWD { get; set; }
        public int TOTAL_PWD_HIST { get; set; }
    }
}
