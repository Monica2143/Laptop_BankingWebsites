using BNSWork.Models;
using System.ComponentModel.DataAnnotations;

namespace BNSWork.ViewModels
{
    public class AccountViewModel: CreateAccountViewModel
    {
        public int Id { get; set; }
    }

    public class CreateAccountViewModel
    {
        [Display(Name = "User")]
        public Guid UserId { get; set; }

        [Required]
        [Display(Name = "Account Number")]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "Account number must be at least 7 digits.")]

        [RegularExpression(@"^212\d{4}$", ErrorMessage = "Account number must start with 212 and be exactly 7 digits long.")]
        public string? AccountNumber { get; set; }

        [Required]
        [Display(Name = "Currency")]
        public int? CurrencyId { get; set; }

       
        [Required]
        [Display(Name = "Card Number")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "Card number must be at least 12 digits.")]

        [RegularExpression(@"^4001\d{8}$", ErrorMessage = "Card number must start with 4001 and be exactly 12 digits long.")]
        public string? CardNumber { get; set; }

        [Display(Name = "Card Expiration Date")]
        public string? CardExpirationDate { get; set; }
        
        [Display(Name = "Card Security Code")]
        [Required]
        public string? CardSecurityCode { get; set; }

        [Required]
        [Display(Name ="Account Type")]
        public AccountType AccountType { get; set; }

        [DataType(DataType.Currency)]
        public double Balance { get; set; }
        public DateTime CreateDate { get; set; }

        public CurrencyViewModel? Currency { get; set; }
        public UserViewModel? User { get; set; }

    }
}