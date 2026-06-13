using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels
{
    public class ResponsiblePersonViewModel
    {
        [Required(ErrorMessage = "الاسم مطلوب!")]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب!")]
        [DataType(DataType.PhoneNumber)]
        [Phone(ErrorMessage = "رقم هاتف غير مقبول")]
        [RegularExpression(@"^(010|012|015|011)\d{8}$", ErrorMessage = "رقم هاتف غير مقبول")]
        public string Phone { get; set; } = null!;
    }
}
