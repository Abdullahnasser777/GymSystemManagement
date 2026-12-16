using System.ComponentModel.DataAnnotations;

namespace GymSystemManagement.ViewModel.PlanModel
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan Name")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description is Required")]
        [StringLength(200, MinimumLength = 7, ErrorMessage = "Description Mest Be Between 7 and 200")]
        public string Description { get; set; }
        [Required(ErrorMessage = " Duration Days Is Required")]
        [Range(1, 365, ErrorMessage = "DurationDays Mest Be Between 1 and 365")]
        [Display(Name="Duration (Days)")]
        public string DurationDays { get; set; }
        [Required(ErrorMessage = " Price Is Required")]
        [Range(0.1, 60000, ErrorMessage = "Price Mest Be Greate Than  0")]
        [Display(Name="Price (EGP)")]
        public decimal Price { get; set; }
    }
}
