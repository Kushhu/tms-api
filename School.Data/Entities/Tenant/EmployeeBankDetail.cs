namespace School.Data.Entities
{
    public class EmployeeBankDetail : ActiveCreateDeleteUpdate
    {
        public Guid EmployeeId { get; set; }

        public string? BankName { get; set; }

        public string? AccountNumber { get; set; }

        public string? Ifsc { get; set; }

        public string? Address { get; set; }

        public string? BranchName { get; set; }

        public string? BranchCode { get; set; }

        public Guid AccountType { get; set; }
    }
}