namespace GymSystemManagement.ViewModel.MemberModel
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; }
        public string? MemberPlanStates { get; set; }
        public string? MemberPlanStartDate { get; set; }
        public string? MemberPlanEndDate { get; set; }
    }
}
