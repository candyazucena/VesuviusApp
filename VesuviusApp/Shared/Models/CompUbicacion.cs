using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace VesuviusApp.Shared.Models
{
    public partial record CompUbicacion
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        public short Regla_Num { get; set; }
        [Key]
        public string Ubi { get; set; }
        public string Zona { get; set; }
        public char Vacio { get; set; }
        public char Para_S_Contado { get; set; }
        public char Tipo_Ubi { get; set; }
        public string Almacen { get; set; }
        public string Localidad { get; set; }
        public char Reservado { get; set; }
        public short Alto { get; set; }
        public short Largo { get; set; }
        public short Ancho { get; set; }
        public char Permite_Negativos { get; set; }
        public string Descripcion { get; set; }
        public DateTime Ultimo_Conteo { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
        public string Laterales_Libres { get; set; }
        public string CustomerNumber { get; set; }
        public string Producto { get; set; }
        public string Tipo { get; set; }
    }
}
