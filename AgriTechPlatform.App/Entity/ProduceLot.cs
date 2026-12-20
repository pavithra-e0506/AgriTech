namespace AgriTechPlatform.App.Entity
{
    public class ProduceLot
    {
        private int _lotId;
        private int _cycleId;
        private string _lotCode = string.Empty;
        private decimal _quantity;
        private decimal _reservePrice;
        private string _status = "Listed";
        private DateTime _listedDate;

        public int LotId { get => _lotId; set => _lotId = value; }
        public int CycleId { get => _cycleId; set => _cycleId = value; }
        public string LotCode { get => _lotCode; set => _lotCode = value; }
        public decimal Quantity { get => _quantity; set => _quantity = value; }
        public decimal ReservePrice { get => _reservePrice; set => _reservePrice = value; }
        public string Status { get => _status; set => _status = value; }
        public DateTime ListedDate { get => _listedDate; set => _listedDate = value; }

        public ProduceLot() { }

        public ProduceLot(int lotId, int cycleId, string lotCode, decimal quantity, decimal reservePrice,
            string status, DateTime listedDate)
        {
            _lotId = lotId;
            _cycleId = cycleId;
            _lotCode = lotCode;
            _quantity = quantity;
            _reservePrice = reservePrice;
            _status = status;
            _listedDate = listedDate;
        }
    }
}