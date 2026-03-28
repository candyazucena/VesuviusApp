using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record DetallesConteoCiclico
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid DetalleId { get; set; }
        public int ConteoId { get; set; }
        public int TipoId { get; set; }
        public string Producto { get; set; }               
        public string Lote { get; set; }
        public int CantidadEnElSistema { get; set; }
        public int CantidadFisica { get; set; }
        public string Ubicacion { get; set; }
        public int EstadoId { get; set; }   
        public bool Activo { get; set; }
        public DateTime FechaDeCreacion { get; set; }
        public DateTime FechaDeModificacion { get; set; }
    }
}