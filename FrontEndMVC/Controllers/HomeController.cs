using FrontEndMVC.Models;
using FrontEndMVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FrontEndMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IApiService _apiService;

        public HomeController(ILogger<HomeController> logger, IApiService apiService)
        {
            _logger = logger;
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Set API base URL for frontend
                //ViewBag.ApiBaseUrl = "http://localhost:7269";
                
                // Fetch form fields and dropdown data in parallel
                var formFieldsTask = _apiService.GetAllFormFieldsAsync();
                var dropdownTask = _apiService.GetDropdownvaluesAsync();

                await Task.WhenAll(formFieldsTask, dropdownTask);

                var formFieldsResponse = await formFieldsTask;
                var dropdownResponse = await dropdownTask;

                // Set form fields
                if (formFieldsResponse.success)
                {
                    ViewBag.FormFields = formFieldsResponse.data;
                    ViewBag.Message = formFieldsResponse.message ?? "Form fields loaded successfully";
                }
                else
                {
                    ViewBag.Error = formFieldsResponse.errorMessage ?? formFieldsResponse.message ?? "Failed to load form fields";
                    ViewBag.FormFields = formFieldsResponse.data;
                }

                // Set dropdown data
                if (dropdownResponse.success)
                {
                    ViewBag.DropdownOptions = dropdownResponse.data;
                    ViewBag.HideShowData = dropdownResponse.hsdata;
                    
                    // Log dropdown data for debugging
                    if (dropdownResponse.data != null && dropdownResponse.data.Any())
                    {
                        _logger.LogInformation("Loaded {Count} dropdown options", dropdownResponse.data.Count);
                    }
                    
                    // Log hide/show data for debugging
                    if (dropdownResponse.hsdata != null && dropdownResponse.hsdata.Any())
                    {
                        _logger.LogInformation("Loaded {Count} hide/show values", dropdownResponse.hsdata.Count);
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to load dropdown data: {Error}", dropdownResponse.errorMessage);
                    ViewBag.DropdownOptions = new List<DropdownOption>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Index action");
                ViewBag.Error = "An error occurred while loading form data";
                ViewBag.FormFields = new List<FormFieldsConfig>();
                ViewBag.DropdownOptions = new List<DropdownOption>();
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitForm(IFormCollection formData)
        {
            try
            {
                // Process the form data
                var submittedData = new Dictionary<string, string>();
                
                foreach (var key in formData.Keys)
                {
                    submittedData[key] = formData[key].ToString();
                }
                
                // Log the submitted data
                _logger.LogInformation("Form submitted with {Count} fields", submittedData.Count);
                
                // Call the API to submit form data
                var formSubmissionRequest = new FormSubmissionRequest
                {
                    FormId = 1,
                    FormData = submittedData,
                    SubmittedBy = "User"
                };
                
                // Use the API service to submit the form
                var apiResponse = await _apiService.SubmitFormDataAsync(formSubmissionRequest);

                if (apiResponse.Success)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Form submitted successfully!",
                        //data = submittedData
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = apiResponse.Message ?? "Failed to submit form data."
                    });
                }

                //if (apiResponse.Success)
                //{
                //    ViewBag.SubmittedData = submittedData;
                //    ViewBag.Message = "Form submitted successfully!";
                //    return View("FormSubmitted");
                //}
                //else
                //{
                //    ViewBag.Error = apiResponse.Message ?? "Failed to submit form data.";
                //    return RedirectToAction("Index");
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing form submission");
                ViewBag.Error = "An error occurred while processing the form submission.";
                return RedirectToAction("Index");
            }
        }

        public IActionResult FormSubmitted()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
