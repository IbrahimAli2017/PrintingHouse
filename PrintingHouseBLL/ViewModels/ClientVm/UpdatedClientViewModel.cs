using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels.ClientVm
{
    public class UpdatedClientViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب!")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "يجب أن يكون الاسم بين 2 و 50 حرف.")]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$",
            ErrorMessage = "الاسم يجب أن يحتوي على حروف فقط.")]
        public string Name { get; set; } = string.Empty;

        public string? CommercialRegister { get; set; }

        [Required(ErrorMessage = "اسم المدينة مطلوب.")]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم الشارع مطلوب.")]
        [StringLength(50, MinimumLength = 2)]
        public string Street { get; set; } = string.Empty;

        public List<ResponsiblePersonViewModel> ResponsiblePersons { get; set; }
            = new();
    }
}