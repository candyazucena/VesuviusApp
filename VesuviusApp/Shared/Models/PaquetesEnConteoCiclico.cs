using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record PaquetesEnConteoCiclico
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid PaqueteId { get; set; }
        public int DetalleId { get; set; }
        public string Producto { get; set; }
        public string Lote { get; set; }
        public int CantidadFisica { get; set; }
        public string Ubicacion { get; set; }
        public string UsuarioId { get; set; }        
        public string Observacion { get; set; }
        public bool Activo { get; set; }
    }
}