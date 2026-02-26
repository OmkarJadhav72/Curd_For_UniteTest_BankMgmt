

using BankMgmt.Application.Interface;
using BankMgmt.Domain.Entity;
using BankMgmt.Infrastructure.Context;

namespace BankMgmt.Application.Services
{
    public class BankService : IBankService
    {
        private readonly AppDbContext _context;
        public BankService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public int AddBank(Bank bank)
        {
            _context.Bank.Add(bank);
            _context.SaveChanges();
            return 1;
        }

        public int DeleteBank(int Id)
        {
            _context.Bank.Remove(_context.Bank.Find(Id));
            _context.SaveChanges();
            return 1;

        }

        public List<Bank> GetAllBank()
        {
            var data = _context.Bank.ToList();
            return data;
        }

        public Bank GetBankById(int Id)
        {
            var data = _context.Bank.Find(Id);
            return data;
        }

        public int UpdateBank(Bank bank)
        {
            _context.Bank.Update(bank);
            _context.SaveChanges();
            return 1;
        }
    }
}
