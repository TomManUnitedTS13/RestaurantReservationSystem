namespace RestaurantReservationSystem.Models
{
    public class Voucher_Redemption
    {
        private int id;
        private int voucherId;
        private int orderId;
        private int userId;
        private decimal discountAmount; 
        private DateTime redeemedAt;
        private string status;  
        public int Id { get => id; set => id = value; }
        public int VoucherId { get => voucherId; set => voucherId = value; }
        public int OrderId { get => orderId; set => orderId = value; }
        public int UserId { get => userId; set => userId = value; }
        public decimal DiscountAmount { get => discountAmount; set => discountAmount = value; }
        public DateTime RedeemedAt { get => redeemedAt; set => redeemedAt = value; }
        public string Status { get => status; set => status = value; }
        public Voucher Voucher { get; set; }
        public Order Order { get; set; }
        public User User { get; set; }
    }
}
