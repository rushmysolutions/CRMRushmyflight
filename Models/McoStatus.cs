namespace RushMyBookings.Crm.Models
{
    public static class McoStatus
    {
        public const string Pending = "0";
        public const string Confirmed = "1";
        public const string RefundedMco = "5";
        public const string VoidedCharge = "6";
        public const string Chargeback = "7";
        public const string Declined = "8";
        public const string ReadyForCharge = "11";

        public static readonly (string Code, string Label)[] All =
        {
        ("0", "Pending"),
        ("1", "Confirmed"),
        ("5", "Refunded the MCO"),
        ("6", "Voided the Charge"),
        ("7", "Chargeback"),
        ("8", "Declined"),
        ("11", "Ready for Charge")
    };
    }

}
