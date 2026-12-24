namespace RestaurantReservationSystem.Models
{
    public class MenuItem
    {
        private int id;
        private string name;
        private string description;
        private string category;
        private bool isAvailable;
        private string image;
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Description { get => description; set => description = value; }
        public string Category { get => category; set => category = value; }
        public bool IsAvailable { get => isAvailable; set => isAvailable = value; }
        public string Image { get => image; set => image = value; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
