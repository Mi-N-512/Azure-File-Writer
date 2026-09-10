using Microsoft.AspNetCore.Mvc;
using WebToFile.Services;
using WebToFile.Models;

namespace WebToFile.Controllers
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
            return View("~/Views/Files/Upload.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Upload(string fileName, string content)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(content))
            {
                ModelState.AddModelError(string.Empty, "File name or content cannot be empty");
                return View("~/Views/Files/Upload.cshtml");
            }
            await _azureFileService.UploadFileAsync(fileName, content);
            ViewBag.Message = "Successfully uploaded file to Azure Storage";
            return View("~/Views/Files/Upload.cshtml");
        }
    }
}