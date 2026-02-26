using BankMgmt.Application.Interface;
using BankMgmt.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BankMgmt.UI.Controllers
{
    public class BankInfoController : Controller
    {
        private readonly IBankService _service;

        public BankInfoController(IBankService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var model = new BankViewModel
            {
                BankInfo = new Domain.Entity.Bank(),
                BankList = _service.GetAllBank()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Create(BankViewModel model)
        {
            var data = model.BankInfo;
            if(data.BankId != 0)
            {
                _service.UpdateBank(data);
            }
            else
            {
                _service.AddBank(data);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var model = new BankViewModel
            {
                BankInfo = _service.GetBankById(id),
                BankList = _service.GetAllBank()
            };

            return View("Index", model);
        }

        
      
        public IActionResult DeleteConfirmed(int id)
        {
            _service.DeleteBank(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
