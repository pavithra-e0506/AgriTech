namespace AgriTechPlatform.App.Entity
{
    public class CropCycle
    {
        private int _cycleId;
        private int _plotId;
        private int _cropId;
        private DateTime _startDate;
        private DateTime _expectedHarvestDate;
        private DateTime? _actualHarvestDate;
        private decimal _harvestedQty;
        private string _status = "Planned";

        public int CycleId { get => _cycleId; set => _cycleId = value; }
        public int PlotId { get => _plotId; set => _plotId = value; }
        public int CropId { get => _cropId; set => _cropId = value; }
        public DateTime StartDate { get => _startDate; set => _startDate = value; }
        public DateTime ExpectedHarvestDate { get => _expectedHarvestDate; set => _expectedHarvestDate = value; }
        public DateTime? ActualHarvestDate { get => _actualHarvestDate; set => _actualHarvestDate = value; }
        public decimal HarvestedQty { get => _harvestedQty; set => _harvestedQty = value; }
        public string Status { get => _status; set => _status = value; }

        public CropCycle() { }

        public CropCycle(int cycleId, int plotId, int cropId, DateTime startDate, DateTime expectedHarvestDate,
            DateTime? actualHarvestDate, decimal harvestedQty, string status)
        {
            _cycleId = cycleId;
            _plotId = plotId;
            _cropId = cropId;
            _startDate = startDate;
            _expectedHarvestDate = expectedHarvestDate;
            _actualHarvestDate = actualHarvestDate;
            _harvestedQty = harvestedQty;
            _status = status;
        }
    }
}