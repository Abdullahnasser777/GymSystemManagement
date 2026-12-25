using GymSystemManagement.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymSystemManagement.Entitys
{
    public class MemberPlan :BaseEntity
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;
        public int MemberId { get; set; }
        public Member Members { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.UtcNow ? "UpComing" : EndDate > DateTime.UtcNow ? "Active" : "Expried";
    }
}
