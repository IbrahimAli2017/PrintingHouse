using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels
{
    public class ResponsiblePersonViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب!")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "الاسم يجب أن يكون بين 2 و 100 حرف.")]
        [Display(Name = "الاسم")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الوصف")]
        [StringLength(500, ErrorMessage = "الوصف لا يمكن أن يزيد عن 500 حرف.")]
        public string? Description { get; set; }

        [Display(Name = "البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح.")]
        [StringLength(150)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب!")]
        [Display(Name = "رقم الهاتف")]
        [Phone(ErrorMessage = "رقم هاتف غير صحيح.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
            ErrorMessage = "رقم الهاتف يجب أن يكون رقم موبايل مصري صحيح.")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}