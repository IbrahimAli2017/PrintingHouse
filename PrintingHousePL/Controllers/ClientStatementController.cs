using Microsoft.AspNetCore.Mvc;
using PrintingHouseBLL.Services.ClientStatement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHousePL.Controllers
{
    public class ClientStatementController : Controller
    {
        private readonly IClientStatementService _service;

        public ClientStatementController(
            IClientStatementService service)
        {
            _service = service;
        }

        public IActionResult Index(int clientId)
        {
            var model =
                _service.GetStatement(clientId);

            return View(model);
        }
    }
}
