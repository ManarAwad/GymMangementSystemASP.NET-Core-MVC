using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.DAL.Data.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace GymManagement.BLL.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Profile Picture Is Required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; } = default;

        [Required(ErrorMessage = "Name Is Required")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name Can Only Contains Letters Or Spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number Is Required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number Must Be a Valid Egyptian Number")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth Is Required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender Is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1 , 9000 , ErrorMessage = "Building Number Must Be Greater than 0")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City Is Required")]
        [StringLength(100 , MinimumLength = 2 , ErrorMessage = "City Must Be Between 2 and 100 Characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "City Can Only Contain Letters Or Spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 and 150 Characters")]
        [RegularExpression(@"^[A-Za-z0-9\s]+$", ErrorMessage = "Street Can Only Contain Letters, Numbers and Spaces")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "Health Record Is Required")]
        public HealthRecordViewModel HealthRecordViewModel { get; set; } = default!;
    }
}
