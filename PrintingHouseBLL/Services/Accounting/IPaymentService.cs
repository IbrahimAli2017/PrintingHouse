using PrintingHouseBLL.ViewModels.Payment;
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
    public interface IPaymentService
    {
            bool PayVendor(PaymentVoucher voucher);

            List<PaymentVoucherListViewModel> GetAll();

            CreatePaymentVoucherViewModel GetCreateModel();

            bool Create(CreatePaymentVoucherViewModel model);

            UpdatePaymentVoucherViewModel GetById(int id);

            bool Update(UpdatePaymentVoucherViewModel model);

            bool Delete(int id);
        }
    }
