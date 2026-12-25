using GymSystemManagement.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystemManagement.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : UserGym
    {
        public void Configure(EntityTypeBuilder<T> builder)
        { 
            builder.Property(x => x.Name)
                .HasColumnType("VarChar")
                .HasMaxLength(60);
            
            builder.Property(x => x.Phone)
                .HasColumnType("VarChar")
                .HasMaxLength(11);

            
            builder.HasIndex(x => x.Phone).IsUnique();
            
            builder.HasIndex(x => x.Email).IsUnique();
            
            builder.ComplexProperty(x => x.Address);
            
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CheckEmail", "Email Like '_%@_%._%'");//Abdullah@Gmail.Com
                t.HasCheckConstraint("CheckPhone", "Len(Phone)=11 And Phone Like '010%' Or Phone Like '011%'  Or Phone Like '012%'  Or Phone Like '015%'");
                
            });
        }
    }
}
