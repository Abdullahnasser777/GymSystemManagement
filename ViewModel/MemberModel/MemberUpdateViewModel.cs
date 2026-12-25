using System.ComponentModel.DataAnnotations;

namespace GymSystemManagement.ViewModel.MemberModel
{
    public class MemberUpdateViewModel
    {   
        public string? Name { get; set; }
        [Required(ErrorMessage = "Email Is reqired")]
        [StringLength(100, ErrorMessage = "Email Can'T Be longer Than 100 Characters")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Phone Number Is reqired")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Must Be A Valid Egypt")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;
        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number Must Be Between 1 And 9000 ")]
        [Display(Name = "Building No...")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "City Is reqired")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 100 Characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Only contain Letters And Spaces")]
        public string City { get; set; } = default!;
        [Required(ErrorMessage = "Country Is reqired")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Country Must Be Between 2 And 150 Characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Country Can Only contain Letters Number")]
        public string Street { get; set; } = default!;
    }
}
