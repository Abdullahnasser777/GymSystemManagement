using GymSystemManagement.Entitys;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymSystemManagement.Contexts
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext>options):base(options) {}

        #region DbSet
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberPlan> MemberPlans { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        #endregion

        #region All_Configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        } 
        #endregion
    }
}
