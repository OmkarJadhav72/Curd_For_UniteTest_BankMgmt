using Xunit;
using Microsoft.EntityFrameworkCore;
using BankMgmt.Infrastructure.Context;
using BankMgmt.Application.Services;
using BankMgmt.Domain.Entity;
using System;
using System.Linq;

namespace BankMgmt.Tests
{
    public class BankServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Fresh DB every test
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void AddBank_ShouldAddBankSuccessfully()
        {
            // Arrange
            var context = GetDbContext();
            var service = new BankService(context);

            var bank = new Bank
            {
                BankName = "Test Bank",
                BankLocation = "NY",
                IFSCCode = "IFSC001"
            };

            // Act
            var result = service.AddBank(bank);

            // Assert
            Assert.Single(context.Bank);
            Assert.Equal(1, result);
        }

        [Fact]
        public void GetAllBank_ShouldReturnAllBanks()
        {
            // Arrange
            var context = GetDbContext();

            context.Bank.Add(new Bank
            {
                BankName = "Bank A",
                BankLocation = "LA",
                IFSCCode = "IFSC002"
            });

            context.SaveChanges();

            var service = new BankService(context);

            // Act
            var result = service.GetAllBank();

            // Assert
            Assert.Single(result);
        }

        [Fact]
        public void GetBankById_ShouldReturnCorrectBank()
        {
            // Arrange
            var context = GetDbContext();

            var bank = new Bank
            {
                BankName = "Find Bank",
                BankLocation = "TX",
                IFSCCode = "IFSC003"
            };

            context.Bank.Add(bank);
            context.SaveChanges();

            var service = new BankService(context);

            // Act
            var result = service.GetBankById(bank.BankId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Find Bank", result.BankName);
        }

        [Fact]
        public void UpdateBank_ShouldUpdateBankSuccessfully()
        {
            // Arrange
            var context = GetDbContext();

            var bank = new Bank
            {
                BankName = "Old Name",
                BankLocation = "FL",
                IFSCCode = "IFSC004"
            };

            context.Bank.Add(bank);
            context.SaveChanges();

            var service = new BankService(context);

            // Act
            bank.BankName = "Updated Name";
            var result = service.UpdateBank(bank);

            // Assert
            var updatedBank = context.Bank.First();
            Assert.Equal("Updated Name", updatedBank.BankName);
            Assert.Equal(1, result);
        }

        [Fact]
        public void DeleteBank_ShouldRemoveBankSuccessfully()
        {
            // Arrange
            var context = GetDbContext();

            var bank = new Bank
            {
                BankName = "Delete Bank",
                BankLocation = "CA",
                IFSCCode = "IFSC005"
            };

            context.Bank.Add(bank);
            context.SaveChanges();

            var service = new BankService(context);

            // Act
            var result = service.DeleteBank(bank.BankId);

            // Assert
            Assert.Empty(context.Bank);
            Assert.Equal(1, result);
        }
    }
}