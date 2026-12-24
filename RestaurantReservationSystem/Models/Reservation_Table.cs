namespace RestaurantReservationSystem.Models
{
    public class Reservation_Table
    {
        private int reservationId;
        private int diningTableId;
        private DateTime assignedAt;
        private int assignedByStaffId;

        public int ReservationId { get => reservationId; set => reservationId = value; }
        public int DiningTableId { get => diningTableId; set => diningTableId = value; }
        public DateTime AssignedAt { get => assignedAt; set => assignedAt = value; }
        public int AssignedByStaffId { get => assignedByStaffId; set => assignedByStaffId = value; }


        public Reservation Reservation { get; set; }
        public DiningTable DiningTable { get; set; }
    }
}
