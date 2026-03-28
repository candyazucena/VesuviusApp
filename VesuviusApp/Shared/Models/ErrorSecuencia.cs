namespace VesuviusApp.Shared.Models
{
    public partial record ErrorSecuencia
    //public partial class ErrorSecuencia
    {
        public string Secuencia { get; set; }
        public string ERROR_NUMBER { get; set; }
        public string ERROR_MESSAGE { get; set; }
    }
}
