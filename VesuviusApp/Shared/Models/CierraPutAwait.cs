using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VesuviusApp.Shared.Models
{
	public partial record CierraPutAwait
	{ 
		public int Opcion { get; set; }
		public string Ola_Num { get; set; }
		public string Producto { get; set; }
		public string Lote_ND { get; set; }
		public string Lote_Prov { get; set; }
		public string Ubi_Actual { get; set; }
		public string Ubi_Sugerida { get; set; }		
	}
}
