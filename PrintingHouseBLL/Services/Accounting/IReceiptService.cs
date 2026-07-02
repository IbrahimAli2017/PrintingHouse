using PrintingHouseBLL.ViewModels.Receipt;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public interface IReceiptService
    {
        public bool ReceiveFromClient(ReceiptVoucher voucher);
            bool Create(CreateReceiptVoucherViewModel model);

            bool Update(UpdateReceiptVoucherViewModel model);

            bool Delete(int id);

            IEnumerable<ReceiptViewModel> GetAll();

            UpdateReceiptVoucherViewModel? GetById(int id);
        
    }
}
