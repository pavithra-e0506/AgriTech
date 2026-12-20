namespace AgriTechPlatform.App.Entity
{
    public class Input
    {
        private int _inputId;
        private string _inputName = string.Empty;
        private string _inputType = string.Empty;
        private decimal _unitCost;
        private string _unit = string.Empty;
        private bool _isRestrictedPesticide;

        public int InputId { get => _inputId; set => _inputId = value; }
        public string InputName { get => _inputName; set => _inputName = value; }
        public string InputType { get => _inputType; set => _inputType = value; }
        public decimal UnitCost { get => _unitCost; set => _unitCost = value; }
        public string Unit { get => _unit; set => _unit = value; }
        public bool IsRestrictedPesticide { get => _isRestrictedPesticide; set => _isRestrictedPesticide = value; }

        public Input() { }

        public Input(int inputId, string inputName, string inputType, decimal unitCost, string unit, bool isRestrictedPesticide)
        {
            _inputId = inputId;
            _inputName = inputName;
            _inputType = inputType;
            _unitCost = unitCost;
            _unit = unit;
            _isRestrictedPesticide = isRestrictedPesticide;
        }
    }
}