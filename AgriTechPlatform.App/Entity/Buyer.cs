namespace AgriTechPlatform.App.Entity
{
    public class Buyer
    {
        private int _buyerId;
        private string _buyerName = string.Empty;
        private string? _companyName;
        private string _phone = string.Empty;
        private string _email = string.Empty;
        private string _city = string.Empty;

        public int BuyerId { get => _buyerId; set => _buyerId = value; }
        public string BuyerName { get => _buyerName; set => _buyerName = value; }
        public string? CompanyName { get => _companyName; set => _companyName = value; }
        public string Phone { get => _phone; set => _phone = value; }
        public string Email { get => _email; set => _email = value; }
        public string City { get => _city; set => _city = value; }

        public Buyer() { }

        public Buyer(int buyerId, string buyerName, string? companyName, string phone, string email, string city)
        {
            _buyerId = buyerId;
            _buyerName = buyerName;
            _companyName = companyName;
            _phone = phone;
            _email = email;
            _city = city;
        }
    }
}