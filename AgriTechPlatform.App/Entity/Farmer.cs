namespace AgriTechPlatform.App.Entity
{
    public class Farmer
    {
        private int _farmerId;
        private string _fullName = string.Empty;
        private string _phone = string.Empty;
        private string _email = string.Empty;
        private string _village = string.Empty;
        private DateTime _createdAt;

        public int FarmerId { get => _farmerId; set => _farmerId = value; }
        public string FullName { get => _fullName; set => _fullName = value; }
        public string Phone { get => _phone; set => _phone = value; }
        public string Email { get => _email; set => _email = value; }
        public string Village { get => _village; set => _village = value; }
        public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }

        public Farmer() { }

        public Farmer(int farmerId, string fullName, string phone, string email, string village, DateTime createdAt)
        {
            _farmerId = farmerId;
            _fullName = fullName;
            _phone = phone;
            _email = email;
            _village = village;
            _createdAt = createdAt;
        }
    }
}