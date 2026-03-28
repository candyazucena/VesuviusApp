using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
    public partial record Prod_Mstr
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
        public Guid RowId { get; set; }
        [Key]
        public string Producto { get; set; }
        public string Extendido { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public string Uni_Medida { get; set; }
        public string Ubi_Definida { get; set; }
        public int Qty_Resurtir { get; set; }
        public int Qty_Reservada { get; set; }
        public int Qty_Paquete_Estandar { get; set; }
        public decimal Peso { get; set; }
        //public double? BoxTypeWeight { get; set; }
        //[Range(0.000000001, double.MaxValue, ErrorMessage = "Ingrese números mayores a 0")]
        public decimal Alto { get; set; }
        public decimal Ancho { get; set; }
        public decimal Largo { get; set; }
        public decimal Cubicacion { get; set; }
        public decimal Precio_Venta { get; set; }
        public decimal Precio_Compra { get; set; }
        public string Substituto { get; set; }
        public string Attributo1 { get; set; }
        public string Attributo2 { get; set; }
        public string Attributo3 { get; set; }
        public string Attributo4 { get; set; }
        public string Attributo5 { get; set; }
        public string Attributo6 { get; set; }
        public string Attributo7 { get; set; }
        public string Attributo8 { get; set; }
        public string Attributo9 { get; set; }
        public string Attributo10 { get; set; }
        public int En_Inventario_Disp { get; set; }
        public int En_Venta { get; set; }
        public int En_Compra { get; set; }
        public int Cantidad_Neta { get; set; }
        public long Inventory_Qty { get; set; }
        public DateTime Ultimo_Conteo { get; set; }
        public string Propietario { get; set; }
        public int Dias_Expiracion { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }

        //[PESO] [decimal](12, 5) NOT NULL,
        //  [ALTO] [decimal](8, 2) NOT NULL,
        //  [ANCHO] [decimal](8, 2) NOT NULL,
        //  [LARGO] [decimal](8, 2) NOT NULL,
        //[CUBICACION] [decimal](14, 5) NOT NULL,	  
        //  [PRECIO_VENTA] [decimal](9, 2) NOT NULL,	  
        //  [PRECIO_COMPRA] [decimal](9, 2) NOT NULL,	  
    }
}
