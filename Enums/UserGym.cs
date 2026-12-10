namespace GymSystemManagement.Enums
{
    public abstract class UserGym : BaseEntity
    {
        public string Name { get; set; }  = default!;
        public string Email { get; set; } = default!;
        public string phone { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public Address Address { get; set; } = default!;
        public Gender Gender { get; set; }


    }
}
