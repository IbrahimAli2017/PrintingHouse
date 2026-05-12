using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class PaperPurchaseInvoice:BaseEntity
	{
		public decimal TotalCost { get; set; }
		public int? OrderNumber { get; set; }

		#region Vendor-Purchase
		public int VendorId { get; set; }

		//NavigationalProperty
		public Vendor Vendor { get; set; }
		#endregion

		#region Item-Purchase

		
		//Navigational Property
		public ICollection<PaperItem> PaperItems { get; set; }
		#endregion
	}
}
