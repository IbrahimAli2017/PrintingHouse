using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels.VendorVm
{
    public class VendorViewModel 
    {
        public int Id { get; set; }

        [Display(Name = "اسم المورد")]
        public string Name { get; set; } = string.Empty;

        public double Balance { get; set; }

        public string? CommercialRegister { get; set; }

        public string City { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;

        public List<ResponsiblePersonViewModel> ResponsiblePersons { get; set; }
            = new();

        #region Helper

        [Display(Name = "العنوان")]
        public string Address => $"{Street} - {City}";

        [Display(Name = "المسؤول")]
        public string ResponsibleNames =>
            ResponsiblePersons.Any()
                ? string.Join(" - ", ResponsiblePersons.Select(x => x.Name))
                : string.Empty;

        [DisplayName("السجل التجاري")]
        public string CommercialRegisterDisplay =>
            string.IsNullOrWhiteSpace(CommercialRegister)
                ? string.Empty
                : CommercialRegister.Length >= 15
                    ? $"{CommercialRegister[..5]}-{CommercialRegister[5..10]}-{CommercialRegister[10..]}"
                    : CommercialRegister;

        #endregion
    }
}