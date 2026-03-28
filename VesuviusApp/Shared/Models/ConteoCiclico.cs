using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;

namespace VesuviusApp.Shared.Models
{
    public partial record ConteoCiclico
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public int ConteoId { get; set; }
        public string CodigoConteo { get; set; }
        [Column("Descripcion")]
        public int EstadoId { get; set; }
        public Guid UsuarioId { get; set; }
        public bool Activo { get; set; }

        public DateTime FechaDeCreacion { get; set; }
        public DateTime FechaDeModificacion { get; set; }
        public string Cliente { get; set; }
    }
}