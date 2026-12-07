using MimeKit;
using RushMyBookings.Crm.Entities;
using RushMyBookings.Crm.Models;
using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.ViewModels;

public sealed class CreateBookingViewModel
{
    public int? BookId { get; set; }
    public List<BookingAttachmentInfo> Attachments { get; set; } = [];

    public bool IsEdit => BookId is > 0;

    [Required(ErrorMessage = "Booking type is required.")]
    [Display(Name = "Booking Type")]
    public string? BookingType { get; set; }

    [Required]
    [Display(Name = "Booking Reference No")]
    public string? ReferenceNo { get; set; }

    [Display(Name = "Language")]
    public int BookingLang { get; set; }

    [Required]
    [Display(Name = "Custom Email Subject")]
    public string? CustomEmailSubject { get; set; }

    //[Required]
    [Display(Name = "PNR")]
    public string? FlightPnr { get; set; }

    [Required]
    [Display(Name = "Traveling Date")]
    public string? TravelDate { get; set; }

    //[Required]
    [Display(Name = "Returning Date")]
    public string? ReturnDate { get; set; }

    [Required]
    [Display(Name = "TFN")]
    public string? Tfn { get; set; }
    public IReadOnlyList<Tfn> Tfns { get; set; } = [];

    [MinLength(1, ErrorMessage = "At least one passenger is required.")]
    public List<PassengerFormModel> Passengers { get; set; } = [new()];

    [Required]
    [Display(Name = "Card Holder Name")]
    public string? CardHolderName { get; set; }

    [Required]
    [Display(Name = "Card Type")]
    public string? CardType { get; set; }

    [Required]
    [ValidCardNumber]

    [Display(Name = "Credit Card No")]
    public string? CardNumber { get; set; }

    [Required]
    [Display(Name = "Expiration Date")]
    public string? ExpiryDate { get; set; }

    [Required]
    [Display(Name = "CVV")]
    public string? Cvv { get; set; }

    [Required]
    [Display(Name = "Inbound No.")]
    public string? InboundPhone { get; set; }

    [Required]
    [Display(Name = "Billing No.")]
    public string? BillingPhone { get; set; }

    [CommaSeparatedEmails]
    [Display(Name = "Email ID")]
    public string? Email { get; set; }

    [Required]
    [Display(Name = "Billing Address")]
    public string? BillingAddress { get; set; }

    [Required]
    [Display(Name = "Zip Code")]
    public string? ZipCode { get; set; }

    [Required]
    [Display(Name = "Airline Confirmation")]
    public string? AirlineConfirmation { get; set; }

    [Required]
    [Display(Name = "Ticket Status")]
    public string TicketStatus { get; set; } = "0";

    [Required]
    [Display(Name = "Class of Booking")]
    public string? ClassType { get; set; }

    [Required]
    [Display(Name = "Supplier")]
    public string? Supplier { get; set; }

    [Required]
    [Display(Name = "Ticket Cost")]
    public string? TicketCost { get; set; }

    [Required]
    [Display(Name = "Airline Name")]
    public string? AirlineName { get; set; }

    [Required]
    [Display(Name = "MCO")]
    public string? McoAmount { get; set; }

    // Computed on server (BookingAmountCalculator.Apply), so no [Required] here
    [Display(Name = "Total")]
    public string? TotalAmount { get; set; }

    [Required]
    [Display(Name = "Split Charges")]
    public string SplitCharges { get; set; } = "no";

    [Required]
    [Display(Name = "MCO Supplier & Mail From")]
    public string? McoSupplier { get; set; }

    [Required]
    [Display(Name = "MCO Status")]
    public string McoStatus { get; set; } = "0";

    // Optional: no [Required]
    [Display(Name = "Partial Refund")]
    public string? PartialRefund { get; set; }

    // Computed on server, so no [Required] here
    [Display(Name = "Net MCO")]
    public string? NetMco { get; set; }

    [Required]
    [Display(Name = "Currency")]
    public string Currency { get; set; } = "USD";

    [Display(Name = "Payment URL")]
    public string? PaymentUrl { get; set; }

    [Required]
    [Display(Name = "Payment Mode")]
    public string PaymentMode { get; set; } = "manual";

    [Display(Name = "Comments")]
    public string? Comment { get; set; }

    public IReadOnlyList<BookingTypeOption> BookingTypes { get; set; } = [];

    public IReadOnlyList<McoSupplierOption> McoSuppliers { get; set; } = [];
    [Display(Name = "Credit Value")]
    public string? CreditValue { get; set; }
}

public sealed class PassengerFormModel
{
    public int PassId { get; set; }

    [Required]
    [Display(Name = "First Name")]
    public string? FirstName { get; set; }

    // Optional: not everyone has a middle name
    [Display(Name = "Middle Name")]
    public string? MiddleName { get; set; }

    [Required]
    [Display(Name = "Last Name")]
    public string? LastName { get; set; }

    [Required]
    [Display(Name = "Gender")]
    public string? Gender { get; set; }

    [Required]
    [Display(Name = "Day")]
    public int? DobDay { get; set; }

    [Required]
    [Display(Name = "Month")]
    public int? DobMonth { get; set; }

    [Required]
    [Display(Name = "Year")]
    public int? DobYear { get; set; }

    [Required]
    [Display(Name = "Ticket No.")]
    public string? TicketNo { get; set; }

    public string? FormattedDob =>
        DobDay is > 0 && DobMonth is > 0 && DobYear is > 0
            ? $"{DobDay.Value:D2}/{DobMonth.Value:D2}/{DobYear.Value}"
            : null;

    
}
public sealed class CommaSeparatedEmailsAttribute : ValidationAttribute
{
    public CommaSeparatedEmailsAttribute()
        : base("Enter at least one valid email address.") { }

    public override bool IsValid(object? value)
    {
        var text = value as string;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var parts = text.Split([',', ';'],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return parts.Length > 0 && parts.All(p => MailboxAddress.TryParse(p, out _));
    }
}

public sealed class ValidCardNumberAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Edit mode mein card masked hota hai, isliye check skip
        if (validationContext.ObjectInstance is CreateBookingViewModel { IsEdit: true })
        {
            return ValidationResult.Success;
        }

        var text = (value as string ?? string.Empty).Trim();

        // Khali ho to [Required] error dega, yahan nahi
        if (text.Length == 0)
        {
            return ValidationResult.Success;
        }

        var digits = text.Replace("-", string.Empty).Replace(" ", string.Empty);

        if (digits.Length < 12 || digits.Length > 19 || !digits.All(char.IsDigit))
        {
            return new ValidationResult("Please enter a valid card number.");
        }

        return PassesLuhn(digits)
            ? ValidationResult.Success
            : new ValidationResult("Please enter a valid card number.");
    }

    private static bool PassesLuhn(string digits)
    {
        int sum = 0;
        bool alternate = false;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int n = digits[i] - '0';

            if (alternate)
            {
                n *= 2;
                if (n > 9) n -= 9;
            }

            sum += n;
            alternate = !alternate;
        }

        return sum % 10 == 0;
    }
}
