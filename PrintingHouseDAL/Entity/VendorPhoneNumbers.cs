using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
    public class VendorPhoneNumbers : BaseEntity
    {
        public string PhoneNumber { get; set; } = null!;
        public int VendorId { get; set; }

        // Navigation Property
        public Vendor Vendor { get; set; } = null!;
    }
}
