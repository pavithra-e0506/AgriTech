namespace AgriTechPlatform.App.Entity
{
    public class Plot
    {
        private int _plotId;
        private int _farmerId;
        private string _plotName = string.Empty;
        private decimal _areaAcres;
        private string _soilType = string.Empty;
        private string _location = string.Empty;

        public int PlotId { get => _plotId; set => _plotId = value; }
        public int FarmerId { get => _farmerId; set => _farmerId = value; }
        public string PlotName { get => _plotName; set => _plotName = value; }
        public decimal AreaAcres { get => _areaAcres; set => _areaAcres = value; }
        public string SoilType { get => _soilType; set => _soilType = value; }
        public string Location { get => _location; set => _location = value; }

        public Plot() { }

        public Plot(int plotId, int farmerId, string plotName, decimal areaAcres, string soilType, string location)
        {
            _plotId = plotId;
            _farmerId = farmerId;
            _plotName = plotName;
            _areaAcres = areaAcres;
            _soilType = soilType;
            _location = location;
        }
    }
}