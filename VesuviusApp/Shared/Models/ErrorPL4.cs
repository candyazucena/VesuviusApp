namespace VesuviusApp.Shared.Models
{
    public partial record ErrorPL4
    {
        public string Secuencia { get; set; }
        public short ERROR_INV { get; set; }
        public string ERROR_MESSAGE { get; set; }
    }
}
