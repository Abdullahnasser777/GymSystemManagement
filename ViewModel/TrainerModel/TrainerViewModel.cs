using GymSystemManagement.Enums;

namespace GymSystemManagement.ViewModel.TrainerModel
{
    public class TrainerViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Phone { get; set; } = default!;

        public string Email { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string Address { get; set; }
        public Speciality Specialties { get; set; }
    }
}
