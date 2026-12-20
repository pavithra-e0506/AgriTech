namespace AgriTechPlatform.App.Entity
{
    public class Sale
    {
        private int _saleId;
        private int _lotId;
        private int _buyerId;
        private decimal _salePrice;
        private decimal _commissionAmt;
        private DateTime _saleDate;

        public int SaleId { get => _saleId; set => _saleId = value; }
        public int LotId { get => _lotId; set => _lotId = value; }
        public int BuyerId { get => _buyerId; set => _buyerId = value; }
        public decimal SalePrice { get => _salePrice; set => _salePrice = value; }
        public decimal CommissionAmt { get => _commissionAmt; set => _commissionAmt = value; }
        public DateTime SaleDate { get => _saleDate; set => _saleDate = value; }

        public Sale() { }

        public Sale(int saleId, int lotId, int buyerId, decimal salePrice, decimal commissionAmt, DateTime saleDate)
        {
            _saleId = saleId;
            _lotId = lotId;
            _buyerId = buyerId;
            _salePrice = salePrice;
            _commissionAmt = commissionAmt;
            _saleDate = saleDate;
        }
    }
}