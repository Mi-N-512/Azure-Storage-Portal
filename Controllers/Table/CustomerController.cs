using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Project_CLDV6212_POE.Models.Table;

namespace Project_CLDV6212_POE.Controllers.Table
{
    public class CustomerController : Controller
    {
        private readonly IConfiguration configuration;
        public CustomerController(IConfiguration configuration) { this.configuration = configuration; }

        public IActionResult Create()
        {
            return View("~/Views/Table/Customer/CreateCustomer.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var table = new TableClient(StorageSettings.Require(configuration, "ConnectionString"), StorageSettings.Require(configuration, "TableName"));
                await table.CreateIfNotExistsAsync();
                await table.AddEntityAsync(customer);
                return RedirectToAction(nameof(Success));
            }
            return View("~/Views/Table/Customer/CreateCustomer.cshtml", customer);
        }

        public IActionResult Success()
        {
            return View("~/Views/Table/Customer/SuccessCustomer.cshtml");
        }
    }
}