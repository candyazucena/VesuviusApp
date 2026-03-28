using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;

namespace VesuviusApp.Shared.Models
{
    public partial record ValidaConteoCiclico
    {        
        public int ConteoId { get; set; }
        public string CodigoConteo { get; set; }
        public string Descripcion { get; set; }
        public Guid UsuarioId { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaDeCreacion { get; set; }
        public DateTime FechaDeModificacion { get; set; }
        public string idTipoCC { get; set; }
        public string TipoCC { get; set; }
    }
}