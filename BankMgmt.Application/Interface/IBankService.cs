using BankMgmt.Domain.Entity;

namespace BankMgmt.Application.Interface
{
public interface IBankService
    {
        int AddBank(Bank bank);
        int UpdateBank(Bank bank);
        int DeleteBank(int Id);
        Bank GetBankById(int Id);
        List<Bank> GetAllBank();
    }
}
