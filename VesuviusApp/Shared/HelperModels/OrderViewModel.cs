namespace VesuviusApp.Shared.HelperModels
{
    public class OrderViewModel
    {
        public string ProductNumber { get; set; }
        public string BoxSerialNumber { get; set; }
        public string BatchNumber { get; set; }

        public int ProductQuantitySet { get; set; }
        public int ProductQuantityValue { get; set; }
        public int ProductBoxQuantitySet { get; set; }
        public int ProductBoxQuantityValue { get; set; }
        public int BoxQuantitySet { get; set; }
        public int BoxQuantityValue { get; set; }

        public string MassSet { get; set; }
        public string MassValue { get; set; }
        public string TimeValue { get; set; }

        public int TareValue { get; set; } = 0;
        public int SerialValue { get; set; } = 0;
        public int CurrentMassValue => SerialValue - TareValue;
    }


    public class ManufactureViewModel
    {
        public string PartNumber { get; set; }
        public string BoxNumber { get; set; }
        public string LotNumber { get; set; }

        //public int PartCountSetInLot { get; set; }
        //public int PartCountValueInLot { get; set; }
        public int PartBoxCountSet { get; set; }
        public int PartBoxCountValue { get; set; }
        public int BoxCountSet { get; set; }
        public int BoxCountValue { get; set; }

        public string TimeValue { get; set; }

    }
}
