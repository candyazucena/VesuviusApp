using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record InvProdCajasXUbi
    {
        public Guid RowId { get; set; }
        public string Ubi { get; set; }
        public string Producto { get; set; }

        public string Lote_ND { get; set; }
        public string Lote_Prov { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha_Fabricacion { get; set; }
        public DateTime Fecha_Expiracion { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public string Propietario { get; set; }
    }
}