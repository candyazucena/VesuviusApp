namespace VesuviusApp.Client.Models
{
    public record MassScaleState
    {
        public decimal? Read { get; set; }
        public decimal? ReadFactor => 0.001M; // TODO: Get value from config/db
        public decimal? Gross => Read * ReadFactor;
        public decimal? Tare { get; set; } //Tare proviene de la BD
        public decimal? Net => Gross - (Tare * ReadFactor); //Bryan 02/07/2021 Tare se almacena en KG, por lo que no necesita multiplicarse por 0.001
    }
}
