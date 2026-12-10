using GymSystemManagement.Enums;

namespace GymSystemManagement.Entitys
{
    public class Session : BaseEntity
    {
        public string	Description  { get; set; } = default!;
        public int Capacity  { get; set; }
        public DateTime StartDate  { get; set; }
        public DateTime EndDate  { get; set; }
        #region RelationShips
        public int TrainerId { get; set; }
        public Trainer Trainers { get; set; } = default!; 
        #endregion
    }
}
