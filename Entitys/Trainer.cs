using GymSystemManagement.Enums;

namespace GymSystemManagement.Entitys
{
    public class Trainer : UserGym
    {
        public  DateTime HireDate { get; set; }

        public Speciality Specialitys { get; set; }
        #region RelationShips
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>(); 
        #endregion
    }
}
