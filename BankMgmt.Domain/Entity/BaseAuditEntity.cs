namespace BankMgmt.Domain.Entity
{
    public class BaseAuditEntity
    {
        public bool IsActive { get; set; } = false;
        public int CreatedBy { get; set; } = 1;
        public int UpdatedBy { get; set; } = 1;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime UpdatedOn { get; set; } = DateTime.Now;

    }
}