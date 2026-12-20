namespace AgriTechPlatform.App.Entity
{
    public class Crop
    {
        private int _cropId;
        private string _cropName = string.Empty;
        private string _category = string.Empty;
        private int _expectedDurationDays;
        private string _unit = "kg";

        public int CropId { get => _cropId; set => _cropId = value; }
        public string CropName { get => _cropName; set => _cropName = value; }
        public string Category { get => _category; set => _category = value; }
        public int ExpectedDurationDays { get => _expectedDurationDays; set => _expectedDurationDays = value; }
        public string Unit { get => _unit; set => _unit = value; }

        public Crop() { }

        public Crop(int cropId, string cropName, string category, int expectedDurationDays, string unit)
        {
            _cropId = cropId;
            _cropName = cropName;
            _category = category;
            _expectedDurationDays = expectedDurationDays;
            _unit = unit;
        }
    }
}