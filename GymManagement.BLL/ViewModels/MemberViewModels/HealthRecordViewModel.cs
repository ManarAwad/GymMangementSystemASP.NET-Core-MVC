using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModels.MemberViewModels
{
    public class HealthRecordViewModel
    {
        [Range(0.1 , 500 , ErrorMessage = "Height Must Be Greater Than 0")]
        public decimal Height { get; set; }

        [Range(0.1, 500, ErrorMessage = "Weight Must Be Greater Than 0")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Blood Type Is Required")]
        [StringLength(3, ErrorMessage = "Blood Type Must Be 3 Characters Or Less")]
        public string BloodType { get; set; } = default!;
        public string? Note { get; set; } = default!;
    }
}
