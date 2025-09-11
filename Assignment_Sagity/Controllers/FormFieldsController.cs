using Assignment_Sagity.Core.IRepository;
using Assignment_Sagity.Core.BaseModel;
using Assignment_Sagity.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Reflection;

namespace Assignment_Sagity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormFieldsController : ControllerBase
    {
        private readonly IFormsFieldsConfigRepository _formConfigRepository;

        public FormFieldsController(IFormsFieldsConfigRepository formConfigRepository)
        {
            _formConfigRepository = formConfigRepository;
        }

        /// <summary>
        /// Gets all form configuration data as JSON
        /// </summary>
        /// <returns>JSON response containing all form configuration data</returns>
        [HttpGet("getall")]
        public async Task<IActionResult> GetAllAsync()
        {
            try
            {
                var apiResponse = await _formConfigRepository.GetAllAsync();
                return apiResponse.success ? Ok(apiResponse) : BadRequest(apiResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new GlobalResponse
                {
                    success = false,
                    message = "An error occurred while retrieving form configurations",
                    errorMessage = ex.Message,
                    data = null
                };
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Gets provider type dropdown options
        /// </summary>
        /// <returns>JSON response containing provider type options</returns>
        [HttpGet("getdropdownvalues")]
        public async Task<IActionResult> GetDropdownvalues()
        {
            try
            {
                var apiResponse = await _formConfigRepository.GetDropDownValues();
                return apiResponse.success ? Ok(apiResponse) : BadRequest(apiResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new GlobalResponse
                {
                    success = false,
                    message = "An error occurred while retrieving form dropdownvalues",
                    errorMessage = ex.Message,
                    data = null
                };
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        /// <returns>Simple health status</returns>
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new { 
                status = "healthy", 
                timestamp = DateTime.Now,
                message = "API is running successfully" 
            });
        }

        /// <summary>
        /// Submits form data to the database
        /// </summary>
        /// <param name="submissionRequest">Form submission data</param>
        /// <returns>JSON response indicating success or failure</returns>
        [HttpPost("submitform")]
        public async Task<IActionResult> SubmitForm([FromBody] FormSubmissionRequest submissionRequest)
        {
            try
            {
                if (submissionRequest == null || submissionRequest.FormData == null || !submissionRequest.FormData.Any())
                {
                    var badRequestResponse = new GlobalResponse
                    {
                        success = false,
                        message = "Invalid form data provided",
                        errorMessage = "Form data cannot be null or empty",
                        data = null
                    };
                    return BadRequest(badRequestResponse);
                }

                var apiResponse = await _formConfigRepository.SubmitFormDataAsync(submissionRequest);
                return apiResponse.success ? Ok(apiResponse) : BadRequest(apiResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new GlobalResponse
                {
                    success = false,
                    message = "An error occurred while submitting form data",
                    errorMessage = ex.Message,
                    data = null
                };
                return StatusCode(500, errorResponse);
            }
        }

    }
}
