namespace RestaurantReservationSystem.Models
{
    public class Reservation
    {
        private int id;
        private int customerId;
        private DateTime startAt;
        private DateTime endAt;
        private string status;
        private int numOfGuests;
        private string note;
        private DateTime createdAt;
        public int Id { get { return id; } set { id = value; } }
        public int CustomerId { get { return customerId; } set { customerId = value; } }
        public DateTime StartAt { get { return startAt; } set { startAt = value; } }
        public DateTime EndAt { get { return endAt; } set { endAt = value; } }
        public string Status { get { return status; } set { status = value; } }
        public int NumOfGuests { get { return numOfGuests; } set { numOfGuests = value; } }
        public string Note { get { return note; } set { note = value; } }
        public DateTime CreatedAt { get { return createdAt; } set { createdAt = value; } }
        public User User { get; set; }
    }
}
