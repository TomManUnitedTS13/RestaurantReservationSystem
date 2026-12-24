namespace RestaurantReservationSystem.Models
{
    public class OrderItem
    {
        private int id;
        private int orderId;
        private int menuItemVariantId;
        private int quantity;
        private int unitPrice;
        private string status;
        public int Id { get => id; set => id = value; }
        public int OrderId { get => orderId; set => orderId = value; }
        public int MenuItemVariantId { get => menuItemVariantId; set => menuItemVariantId = value; }
        public int Quantity { get => quantity; set => quantity = value; }
        public int UnitPrice { get => unitPrice; set => unitPrice = value; }
        public string Status { get => status; set => status = value; }
        public Order Order { get; set; }
        public MenuItemVariant MenuItemVariant { get; set; }
    }
}
