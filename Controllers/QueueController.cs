using Microsoft.AspNetCore.Mvc;
using Project_CLDV6212_POE.Models.Queue;
using Project_CLDV6212_POE.Views.Queue;
namespace Project_CLDV6212_POE.Controllers;
public class QueueController : Controller
{
    private readonly AzureQueueService service;
    public QueueController(AzureQueueService service) { this.service = service; }
    public IActionResult Index() => View("~/Views/Queue/QueueView.cshtml");
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Order order)
    {
        order.OrderId = Guid.NewGuid().ToString();
        ModelState.Remove(nameof(order.OrderId));
        if (!ModelState.IsValid) return View("~/Views/Queue/QueueView.cshtml", order);
        await service.SendMessageAsync(order);
        return RedirectToAction(nameof(Index));
    }
}
