using GymSystemManagement.Enums;

namespace GymSystemManagement.Entitys
{
    public class MemberPlan :BaseEntity
    {
        public int PlansId { get; set; }
        public Plan Plan { get; set; } = default!;
        public int MemberId { get; set; }
        public Member Members { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
