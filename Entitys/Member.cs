using GymSystemManagement.Enums;

namespace GymSystemManagement.Entitys
{
    public class Member : UserGym
    {
        public string? Photo { get; set; }

        #region RelationShips
        public ICollection<MemberPlan> Membersubscriptions { get; set; } = new HashSet<MemberPlan>();

        #endregion
    }
}
