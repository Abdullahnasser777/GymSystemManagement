using GymSystemManagement.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystemManagement.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x=>x.Trainers)
                .WithMany(x=>x.TrainerSessions)
                .HasForeignKey(x=>x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
           
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionCapacity", "Capacity between 1 and 25");
                t.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");
            });
        }
    }
}
