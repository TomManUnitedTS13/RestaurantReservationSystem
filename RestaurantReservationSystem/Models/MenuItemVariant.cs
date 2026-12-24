namespace RestaurantReservationSystem.Models
{
    public class MenuItemVariant
    {
        private int id;
        private int menuItemId;
        private string variantName;
        private decimal price;
        private bool isAvailable;

        public int Id { get => id; set => id = value; }
        public int MenuItemId { get => menuItemId; set => menuItemId = value; }
        public string VariantName { get => variantName; set => variantName = value; }
        public decimal Price { get => price; set => price = value; }
        public bool IsAvailable { get => isAvailable; set => isAvailable = value; }

        public MenuItem MenuItem { get; set; }
    }
}
