using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class PaperItem:BaseEntity
	{
		//Id will be Code P001
		public decimal UnitPrice { get; set; }
		public int NumberOfUnits { get; set; }
		public decimal Width { get; set; }
		public decimal Length { get; set; }

		public decimal? Quantity { get; set; }
		public string PaperType { get; set; }
		public int? OrderNumber { get; set; }

		#region Purchase-Item
		public int PaperPurchaseInvoiceId { get; set; }
		public PaperPurchaseInvoice PaperPurchaseInvoice { get; set; } 
		#endregion

	}
}
