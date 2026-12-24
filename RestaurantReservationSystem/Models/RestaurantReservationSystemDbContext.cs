using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RestaurantReservationSystem.Models
{
    public class RestaurantReservationSystemDbContext
    : IdentityDbContext<User, Role, int>
    {
        public RestaurantReservationSystemDbContext(
            DbContextOptions<RestaurantReservationSystemDbContext> options)
            : base(options)
        {
        }

        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<MenuItemVariant> MenuItemVariants { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DiningTable> Tables { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Reservation_Table> ReservationTables { get; set; }
        public DbSet<Voucher_Redemption> VoucherRedemptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
                entity.Property(x => x.Description).HasMaxLength(1000);
                entity.Property(x => x.Category).HasMaxLength(100);
                entity.Property(x => x.Image).HasMaxLength(500);
            });

            modelBuilder.Entity<MenuItemVariant>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.VariantName).IsRequired().HasMaxLength(200);
                entity.Property(x => x.Price).HasPrecision(18, 2);
                entity.HasOne(x => x.MenuItem)
                    .WithMany()
                    .HasForeignKey(x => x.MenuItemId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.Email)
                    .HasColumnName("Email")
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(x => x.PasswordHash)
                    .HasColumnName("Password")
                    .IsRequired();

                entity.Property(x => x.PhoneNumber)
                    .HasColumnName("Phone")
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(x => x.CreatedAt)
                    .HasColumnName("CreatedAt")
                    .IsRequired();

                entity.Property(x => x.Image)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Notification>(entity => { 
                entity.HasKey(x => x.Id); 
                entity.Property(x => x.Title).IsRequired().HasMaxLength(200); 
                entity.Property(x => x.Message).IsRequired().HasMaxLength(1000); 
                entity.Property(x => x.Type).HasMaxLength(50); 
                entity.HasOne(x => x.User)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict); });

            modelBuilder.Entity<Order>(entity => {
                entity.HasKey(x => x.Id); 
                entity.Property(x => x.Status).IsRequired().HasMaxLength(50); 
                entity.HasOne(x => x.Reservation) 
                .WithMany() 
                .HasForeignKey(x => x.ReservationId) 
                .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Staff)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); });
            
            modelBuilder.Entity<OrderItem>(entity => { 
                entity.HasKey(x => x.Id); 
                entity.HasOne(x => x.Order)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.MenuItemVariant)
                .WithMany()
                .HasForeignKey(x => x.MenuItemVariantId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payment>(entity => { 
                entity.HasKey(x => x.Id); 
                entity.Property(x => x.Method)
                .IsRequired()
                .HasMaxLength(50); 
                entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);
                entity.Property(x => x.ProviderReference).HasMaxLength(500);
                entity.HasOne(x => x.Order)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict); });

            modelBuilder.Entity<Reservation>(entity => {
                entity.HasKey(x => x.Id); 
                entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
                entity.Property(x => x.Note).HasMaxLength(1000);
                entity.HasOne(x => x.User)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); });

            modelBuilder.Entity<DiningTable>(entity => {
                entity.ToTable("Tables");
                entity.HasKey(x => x.ID); 
                entity.Property(x => x.Number)
                .IsRequired()
                .HasMaxLength(20); 
                entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50); });

            modelBuilder.Entity<Voucher>(entity => { 
                entity.HasKey(x => x.Id); 
                entity.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50); 
                entity.Property(x => x.DiscountType)
                .IsRequired()
                .HasMaxLength(50); 
                entity.HasIndex(x => x.Code)
                .IsUnique(); 
            });
            modelBuilder.Entity<Reservation_Table>(entity =>
            {
                entity.HasKey(x => new { x.ReservationId, x.DiningTableId });
                entity.HasOne(x => x.Reservation)
                    .WithMany()
                    .HasForeignKey(x => x.ReservationId);
                entity.HasOne(x => x.DiningTable)
                    .WithMany()
                    .HasForeignKey(x => x.DiningTableId);
            });

            modelBuilder.Entity<Voucher_Redemption>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.DiscountAmount).HasPrecision(18, 2);
                entity.HasOne(x => x.Voucher)
                    .WithMany()
                    .HasForeignKey(x => x.VoucherId);
                entity.HasOne(x => x.Order)
                    .WithMany()
                    .HasForeignKey(x => x.OrderId);
                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId);
            });
        }
    }
}
