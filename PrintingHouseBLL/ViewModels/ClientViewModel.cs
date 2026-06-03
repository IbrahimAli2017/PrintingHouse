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
		public List<string> PhoneNumbers { get; set; }


		public string CommercialRegister { get; set; }
		public string ResponsibleFname { get; set; }
		public string ResponsibleLname { get; set; }
		public string City { get; set; }
		public string Street { get; set; }
		#region Helper
		[Display(Name = "العنوان")]
		public string Address => $"{Street} - {City}";
		[Display(Name = "المسؤول")]
		public string ResponsibleName => $"{ResponsibleFname} {ResponsibleLname}";
		[DisplayName("السجل التجاري")]
		public string CommercialRegisterDisplay => $"{CommercialRegister[..5]}-{CommercialRegister[5..10]}-{CommercialRegister[10..]}";
		#endregion




	}
}
