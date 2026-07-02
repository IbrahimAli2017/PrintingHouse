using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels
{
    public abstract class OrganizationViewModelBase
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[\u0600-\u06FFa-zA-Z\s]+$")]
        public string Name { get; set; } = string.Empty;

        public string? CommercialRegister { get; set; }

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Street { get; set; } = string.Empty;

        public List<ResponsiblePersonViewModel> ResponsiblePersons { get; set; }
            = new();
        public string Address => $"{Street} - {City}";
        public string CommercialRegisterDisplay =>
        string.IsNullOrEmpty(CommercialRegister)
            ? string.Empty
            : (CommercialRegister.Length >= 10
                ? $"{CommercialRegister[..5]}-{CommercialRegister[5..10]}-{CommercialRegister[10..]}"
                : CommercialRegister);
    }
}