
using GymSystemManagement.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymSystemManagement.Entitys
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; }
        public string DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        #region RelationShips
        public ICollection<MemberPlan> PlanaSpeciality { get; set; } = new HashSet<MemberPlan>();

        #endregion
    }
}
