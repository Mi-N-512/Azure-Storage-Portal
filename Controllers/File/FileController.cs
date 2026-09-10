using Microsoft.AspNetCore.Mvc;
using Project_CLDV6212_POE.Views.File;

namespace Project_CLDV6212_POE.Controllers.File
{
    public class FileController : Controller
    {
        private readonly AzureFileService _azureFileService;

        public FileController(AzureFileService azureFileService)
        {
            _azureFileService = azureFileService;
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View("~/Views/File/UploadFile.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Upload(string fileName, string content)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(content))
            {
                ModelState.AddModelError(string.Empty, "File name or content cannot be empty");
                return View("~/Views/File/UploadFile.cshtml");
            }
            await _azureFileService.UploadFileAsync(fileName, content);
            ViewBag.Message = "Successfully uploaded file to Azure Storage";
            return View("~/Views/File/UploadFile.cshtml");
        }
    }
}