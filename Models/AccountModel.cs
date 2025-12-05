namespace DemoBankApp.Models
{
    public class AccountModel
    {
        public Guid Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateOnly BirthdayDate { get; set; }
        public string TaxNumber { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }
    }
}
