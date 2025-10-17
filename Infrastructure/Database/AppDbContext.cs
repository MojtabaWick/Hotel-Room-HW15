using HW_w15.Entities;
using HW_w15.Enums;
using Microsoft.EntityFrameworkCore;

namespace HW_w15.Infrastructure.Database
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users {  get; set; }
        public DbSet<HotelRoom> Rooms { get; set; }
        public DbSet<RoomDetail> RoomDetails { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Hotel-Room;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<User>()
                .Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<HotelRoom>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();

            modelBuilder.Entity<HotelRoom>()
                .Property(r => r.RoomNumber)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<HotelRoom>()
                .HasOne(r => r.RoomDetail)
                .WithOne(d => d.Room)
                .HasForeignKey<RoomDetail>(d => d.RoomId);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Room)
                .WithMany(h => h.Reservations)
                .HasForeignKey(r => r.RoomId);

            modelBuilder.Entity<Reservation>()
                .Property(r => r.Status)
                .HasConversion<string>();

            modelBuilder.Entity<RoomDetail>()
                .HasKey(r=>r.RoomId);


            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "1234", Role = Role.Admin , CreatedAt = new DateTime(2024, 1, 1) },
                new User { Id = 2, Username = "reception", Password = "1234", Role = Role.Receptionist , CreatedAt = new DateTime(2024, 1, 1) },
                new User { Id = 3, Username = "user", Password = "1234", Role = Role.NormalUser , CreatedAt = new DateTime(2024, 1, 1) }
            );

            modelBuilder.Entity<HotelRoom>().HasData(
                new HotelRoom { Id = 1, RoomNumber = "101", Capacity = 2, PricePerNight = 500000 , CreatedAt = new DateTime(2024, 1, 1) },
                new HotelRoom { Id = 2, RoomNumber = "102", Capacity = 3, PricePerNight = 700000 , CreatedAt = new DateTime(2024, 1, 1) }
            );
        }
    }
}
