using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
	public partial record PutAwaitList
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity), DefaultValue("NEWSEQUENTIALID()")]
		public Guid RowId { get; set; }
		
		public string Ola_Num { get; set; }

		public string Linea_Num { get; set; }

		public string Ubi_Actual { get; set; }
		public string Ubi_Sugerida{ get; set; }

		public string Producto { get; set; }

		public string Lote_ND { get; set; }
		public string Lote_Prov { get; set; }
		public int Cantidad { get; set; }
		public string Usuario_ID { get; set; }
		public DateTime Fecha_Creacion { get; set; }
		public char Estado { get; set; }
	}
}
