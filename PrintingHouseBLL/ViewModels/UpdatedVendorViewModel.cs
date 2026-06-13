using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels
{
    public class UpdatedVendorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المورد مطلوب!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "يجب ان يكون الاسم من حرفين إلى 100 حرف")]
        public string Name { get; set; } = null!;

        [RegularExpression(@"^(\d{15})?$", ErrorMessage = "رقم سجل تجاري غير مقبول - يجب ان يكون 15 رقم أو تركه فارغ")]
        public string? CommercialRegister { get; set; }

        [Required(ErrorMessage = "المدينة مطلوبة")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "اسم المدينة لا يتعدى ال 50 حرف")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "اسم الشارع مطلوب")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "اسم الشارع لا يتعدى ال 50 حرف")]
        public string Street { get; set; } = null!;

        [MinLength(1, ErrorMessage = "يجب اضافة شخص مسؤول واحد على الاقل")]
        public List<ResponsiblePersonViewModel> ResponsiblePersons { get; set; } = new();
    }
}
