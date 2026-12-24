namespace RestaurantReservationSystem.Models
{
    public class Voucher
    {
        private int id;
        private string code;
        private string discountType;
        private int discountValue;
        private int minOrderAmount;
        private DateTime startAt;
        private DateTime expiresAt;
        private int usageLimit;
        private bool isActive;
        public int Id { get => id; set => id = value; }
        public string Code { get => code; set => code = value; }
        public string DiscountType { get => discountType; set => discountType = value; }
        public int DiscountValue { get => discountValue; set => discountValue = value; }
        public int MinOrderAmount { get => minOrderAmount; set => minOrderAmount = value; }
        public DateTime StartAt { get => startAt; set => startAt = value; }
        public DateTime ExpiresAt { get => expiresAt; set => expiresAt = value; }
        public int UsageLimit { get => usageLimit; set => usageLimit = value; }
        public bool IsActive { get => isActive; set => isActive = value; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
