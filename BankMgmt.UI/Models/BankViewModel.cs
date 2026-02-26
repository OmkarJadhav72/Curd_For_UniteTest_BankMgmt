using BankMgmt.Domain.Entity;

namespace BankMgmt.UI.Models
{
    public class BankViewModel
    {
        public Bank BankInfo { get;set; }
        public List<Bank> BankList { get; set; }
    }
}
