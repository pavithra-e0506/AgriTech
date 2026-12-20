namespace AgriTechPlatform.App.Entity
{
    public class InputUsage
    {
        private int _usageId;
        private int _cycleId;
        private int _inputId;
        private decimal _quantity;
        private DateTime _appliedDate;
        private decimal _totalCost;

        public int UsageId { get => _usageId; set => _usageId = value; }
        public int CycleId { get => _cycleId; set => _cycleId = value; }
        public int InputId { get => _inputId; set => _inputId = value; }
        public decimal Quantity { get => _quantity; set => _quantity = value; }
        public DateTime AppliedDate { get => _appliedDate; set => _appliedDate = value; }
        public decimal TotalCost { get => _totalCost; set => _totalCost = value; }

        public InputUsage() { }

        public InputUsage(int usageId, int cycleId, int inputId, decimal quantity, DateTime appliedDate, decimal totalCost)
        {
            _usageId = usageId;
            _cycleId = cycleId;
            _inputId = inputId;
            _quantity = quantity;
            _appliedDate = appliedDate;
            _totalCost = totalCost;
        }
    }
}