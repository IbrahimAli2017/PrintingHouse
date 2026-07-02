using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public class LedgerAccountService : ILedgerAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LedgerAccountService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<LedgerAccountViewModel> GetCashAccounts()
        {
            var accounts = _unitOfWork
                .GetRepository<LedgerAccount>()
                .GetAll(x =>
                    x.AccountType == AccountType.Cash ||
                    x.AccountType == AccountType.Bank);

            return _mapper.Map<IEnumerable<LedgerAccountViewModel>>(accounts);
        }

        public IEnumerable<LedgerAccountViewModel> GetBankAccounts()
        {
            var accounts = _unitOfWork
                .GetRepository<LedgerAccount>()
                .GetAll(x => x.AccountType == AccountType.Bank);

            return _mapper.Map<IEnumerable<LedgerAccountViewModel>>(accounts);
        }

        public IEnumerable<LedgerAccountViewModel> GetPaymentAccounts()
        {
            var accounts = _unitOfWork
                .GetRepository<LedgerAccount>()
                .GetAll(x =>
                    x.AccountType == AccountType.Cash ||
                    x.AccountType == AccountType.Bank);

            return _mapper.Map<IEnumerable<LedgerAccountViewModel>>(accounts);
        }

        public LedgerAccountViewModel? GetById(int id)
        {
            var account = _unitOfWork
                .GetRepository<LedgerAccount>()
                .GetById(id);

            if (account == null)
                return null;

            return _mapper.Map<LedgerAccountViewModel>(account);
        }
    }
}
