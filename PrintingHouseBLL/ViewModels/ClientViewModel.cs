using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels
{
	public class ClientViewModel
	{
		public int Id { get; set; }
		[Display(Name = "اسم العميل")]
		public string Name { get; set; }

		[Display(Name = "رقم الهاتف")]
		public List<string> PhoneNumbers { get; set; } = new();

		public double Balance { get; set; } = 0.0;


		public string? CommercialRegister { get; set; }
		public string ResponsibleFname { get; set; } = string.Empty;
		public string ResponsibleLname { get; set; } = string.Empty;
		public string City { get; set; } = string.Empty;
		public string Street { get; set; } = string.Empty;
		#region Helper
		[Display(Name = "العنوان")]
		public string Address => $"{Street} - {City}";
		[Display(Name = "المسؤول")]
		public string ResponsibleName => $"{ResponsibleFname} {ResponsibleLname}".Trim();
		[DisplayName("السجل التجاري")]
		public string CommercialRegisterDisplay =>
			string.IsNullOrEmpty(CommercialRegister) ? string.Empty :
			$"{CommercialRegister[..5]}-{CommercialRegister[5..10]}-{CommercialRegister[10..]}";
		#endregion




	}
}
