using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace VesuviusApp.Shared.Models
{
    public partial record TareaCC
    {
        public string Ubicacion { get; set; }
        public string Producto { get; set; }
        public string Lote { get; set; }
        [Column("CantidadEnElSistema")]
        public int Cantidad { get; set; }
        //[NotMapped]
        public string Estado { get; set; }
        public int EstadoId { get; set; }
    }
}