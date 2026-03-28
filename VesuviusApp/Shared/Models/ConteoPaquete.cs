using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public class ConteoPaquete
    {
        [Column("CantidadFisica")]
        public int Cantidad { get; set; }
        public int PaqueteId { get; set; }
    }
}