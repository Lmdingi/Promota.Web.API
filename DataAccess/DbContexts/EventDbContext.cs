using DataAccess.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DbContexts
{
    public class EventDbContext: DbContext
    {
        // props
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<UserRating> UserRatings { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }

        // fields

        // ctors
        public EventDbContext(DbContextOptions<EventDbContext> options) : base(options)
        {
            
        }

        // methods
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Event Attendees (Many-to-Many)
            modelBuilder.Entity<Event>()
    .HasMany(e => e.Attendees)
    .WithMany(u => u.AttendingEvents)
    .UsingEntity<Dictionary<string, object>>(
        "EventAttendees",
        j => j
            .HasOne<User>()
            .WithMany()
            .HasForeignKey("AttendeesId")
            .OnDelete(DeleteBehavior.Restrict), // 👈 Prevent cascade path

        j => j
            .HasOne<Event>()
            .WithMany()
            .HasForeignKey("EventsId")
            .OnDelete(DeleteBehavior.Restrict), // 👈 Prevent cascade path

        j =>
        {
            j.HasKey("EventsId", "AttendeesId");
            j.ToTable("EventAttendees");
        });

            // Event Creator (One-to-Many)
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Creator)
                .WithMany(u => u.CreatedEvents)
                .HasForeignKey(e => e.CreatorId);

            // UserRating (Self-referencing many-to-many with payload)
            modelBuilder.Entity<UserRating>()
                .HasKey(r => new { r.RaterId, r.RatedUserId });

            modelBuilder.Entity<UserRating>()
                .HasOne(r => r.Rater)
                .WithMany(u => u.RatingsGiven)
                .HasForeignKey(r => r.RaterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRating>()
                .HasOne(r => r.RatedUser)
                .WithMany(u => u.RatingsReceived)
                .HasForeignKey(r => r.RatedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserSubscription (Self-referencing many-to-many with payload)
            modelBuilder.Entity<UserSubscription>()
                .HasKey(s => new { s.SubscriberId, s.SubscribedToId });

            modelBuilder.Entity<UserSubscription>()
                .HasOne(s => s.Subscriber)
                .WithMany(u => u.SubscriptionsGiven)
                .HasForeignKey(s => s.SubscriberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserSubscription>()
                .HasOne(s => s.SubscribedTo)
                .WithMany(u => u.SubscriptionsReceived)
                .HasForeignKey(s => s.SubscribedToId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
