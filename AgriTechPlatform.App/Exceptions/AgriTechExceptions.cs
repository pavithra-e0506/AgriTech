namespace AgriTechPlatform.App.Exceptions
{
    // Base project exception
    public class AgriTechException : Exception
    {
        public AgriTechException(string message) : base(message) { }
        public AgriTechException(string message, Exception innerException) : base(message, innerException) { }
    }

    // BR1: Overlapping crop cycles on the same plot
    public class OverlappingCropCycleException : AgriTechException
    {
        public OverlappingCropCycleException(string message) : base(message) { }
    }

    // BR2: Restricted pesticide within 14 days before expected harvest
    public class RestrictedPesticideException : AgriTechException
    {
        public RestrictedPesticideException(string message) : base(message) { }
    }

    // BR3: Produce lot quantity exceeds available harvested quantity
    public class InsufficientHarvestException : AgriTechException
    {
        public InsufficientHarvestException(string message) : base(message) { }
    }

    // BR4: Sale price lower than lot reserve price
    public class PriceBelowReserveException : AgriTechException
    {
        public PriceBelowReserveException(string message) : base(message) { }
    }

    // Record not found
    public class RecordNotFoundException : AgriTechException
    {
        public RecordNotFoundException(string message) : base(message) { }
    }

    // Invalid state transition or input validation
    public class InvalidOperationRuleException : AgriTechException
    {
        public InvalidOperationRuleException(string message) : base(message) { }
    }
}