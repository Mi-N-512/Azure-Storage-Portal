using Microsoft.AspNetCore.Mvc;
using Project_CLDV6212_POE.Views.Blob;

using Project_CLDV6212_POE.Views.Blob;

namespace Project_CLDV6212_POE.Controllers.Blob
{
    public class BlobController : Controller
    {
        private readonly AzureBlobService _azureBlobService;

        public BlobController(AzureBlobService azureBlobService)
        {
            _azureBlobService = azureBlobService;
        }

        public IActionResult Index()
        {
            return View("~/Views/Blob/BlobUpload.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Index(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var result = await _azureBlobService.UploadFileAsync(file, "Projectcontainertest");
                ViewBag.Message = "Upload successfully";
            }
            return View("~/Views/Blob/BlobUpload.cshtml");
        }
    }
}