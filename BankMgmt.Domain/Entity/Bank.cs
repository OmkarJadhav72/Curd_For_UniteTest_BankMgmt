using System.ComponentModel.DataAnnotations;

namespace BankMgmt.Domain.Entity
{
    public class Bank:BaseAuditEntity
    {
        [Key]
        public int BankId { get; set; } 
        [Required(ErrorMessage ="Name Is Required")]
        public string BankName { get; set; }
        [Required(ErrorMessage = "Location Is Required")]
        public string BankLocation { get; set; }
        [Required(ErrorMessage = "IFSC Code Is Required")]
        public string IFSCCode { get; set; }
    }
}   
