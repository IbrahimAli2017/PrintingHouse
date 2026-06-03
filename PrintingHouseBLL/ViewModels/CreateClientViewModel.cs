using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels
{
	public class CreateClientViewModel
	{
		[Required(ErrorMessage ="الاسم مطلوب!")]
		[StringLength(50,MinimumLength =2 ,ErrorMessage ="يجب ان يكون عدد حروف الاسم من حرفين ل 50 حرف ")]
		[RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$" ,ErrorMessage = "الاسم لابد ان يحتوى على حروف فقط")]
		public string Name { get; set; }

		[Required(ErrorMessage ="رقم الهاتف مطلوب!")]
		[DataType(DataType.PhoneNumber)]
		[Phone(ErrorMessage = "رقم هاتف غير مقبول")]
		[RegularExpression(@"^(010|012|015|011)\d{8}$",ErrorMessage ="رقم هاتف غير مقبول")]
		public string PhoneNumber1 { get; set; }
	
		[DataType(DataType.PhoneNumber)]
		[Phone(ErrorMessage = "رقم هاتف غير مقبول")]
		[RegularExpression(@"^(010|012|015|011)\d{8}$", ErrorMessage = "رقم هاتف غير مقبول")]
		public string? PhoneNumber2 { get; set; }
		[Required(ErrorMessage = "السجل التجاري مطلوب")]
		[RegularExpression(@"^\d{15}$",ErrorMessage ="رقم سجل تجاري غير مقبول - يجب ان يكون 15 رقم")]
		public string CommercialRegister { get; set; }
		[Required(ErrorMessage = "اسم المدينة مطلوب")]
		[StringLength(50,MinimumLength =2,ErrorMessage ="اسم المدينة لا يتعدى ال 50 حرف")]
		[RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$")]
		public string City { get; set; }

		[Required(ErrorMessage = "اسم الشارع مطلوب")]
		[StringLength(50, MinimumLength = 2, ErrorMessage = "اسم الشارع لا يتعدى ال 50 حرف")]
		public string Street { get; set; }
		[Required(ErrorMessage = "الاسم مطلوب!")]
		[StringLength(50, MinimumLength = 2, ErrorMessage = "يجب ان يكون عدد حروف الاسم من حرفين ل 50 حرف ")]
		[RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$")]
		public string ResponsibleFname { get; set; } = null!;
		[Required(ErrorMessage = "الاسم مطلوب!")]
		[StringLength(50, MinimumLength = 2, ErrorMessage = "يجب ان يكون عدد حروف الاسم من حرفين ل 50 حرف ")]
		[RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$")]
		public string ResponsibleLname { get; set; } = null!;
	}
}
