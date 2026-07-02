using Microsoft.AspNetCore.Mvc;
using PrintingHouseBLL.Services.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHousePL.Controllers
{
    public class VendorStatementController : Controller
    {
        private readonly IVendorStatementService _service;

        public VendorStatementController(
            IVendorStatementService service)
        {
            _service = service;
        }

        public IActionResult Index(int vendorId)
        {
            var model = _service.GetStatement(vendorId);

            if (model == null)
                return NotFound();

            return View(model);
        }
    }
}
