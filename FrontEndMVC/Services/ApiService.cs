using FrontEndMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FrontEndMVC.Services
{
    public class FormFieldsDropdown
    {
        
        public int FieldId { get; set; }
        public int OptionId { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? FieldName { get; set; } = string.Empty;
        public string? Value { get; set; } = string.Empty;
        public string? FieldType { get; set; } = string.Empty;
        public string? Placeholder { get; set; }
        public bool? IsRequired { get; set; }
    }

    public class FormSubmissionResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
        public object? Data { get; set; }
    }

    public class FormSubmissionRequest
    {
        public int FormId { get; set; }
        public Dictionary<string, string> FormData { get; set; } = new Dictionary<string, string>();
        public string? SubmittedBy { get; set; }
    }

    public interface IApiService
    {
        Task<FormFieldsResponse> GetAllFormFieldsAsync();
        Task<DropdownResponse> GetDropdownvaluesAsync();
        Task<FormSubmissionResponse> SubmitFormDataAsync(FormSubmissionRequest submissionRequest);
        //Task<DropdownResponse> GetOutcomesAsync();
        //Task<DropdownResponse> GetStatesAsync();
    }

    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiService> _logger;

        public ApiService(IHttpClientFactory httpClientFactory, ILogger<ApiService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
            _logger = logger;
        }
        //public async Task<FormFieldsResponse> GetAllFormFieldsAsync()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Calling API to get all form fields");

        //        var response = await _httpClient.GetAsync("/api/FormFields/getall");

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
        //            return new FormFieldsResponse
        //            {
        //                success = false,
        //                message = "API call failed",
        //                errorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}",
        //                data = new List<FormFieldsConfig>()
        //            };
        //        }

        //        var jsonContent = await response.Content.ReadAsStringAsync();

        //        var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(
        //            jsonContent,
        //            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        //        );

        //        var formFieldsResponse = new FormFieldsResponse
        //        {
        //            success = apiResponse?.success ?? false,
        //            message = apiResponse?.message,
        //            errorMessage = apiResponse?.errorMessage,
        //            data = new List<FormFieldsConfig>()
        //        };

        //        if (apiResponse?.success == true)
        //        {
        //            try
        //            {
        //                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        //                if (apiResponse.data.ValueKind == JsonValueKind.Array)
        //                {
        //                    // Deserialize list
        //                    formFieldsResponse.data = apiResponse.data.Deserialize<List<FormFieldsConfig>>(
        //                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        //                    ) ?? new List<FormFieldsConfig>();
        //                }
        //                else if (apiResponse.data.ValueKind == JsonValueKind.Object)
        //                {
        //                    // Wrap single object in a list
        //                    var singleItem =
        //                         JsonSerializer.Deserialize<FormFieldsConfig>(JsonSerializer.Serialize(apiResponse.data), options);

        //                    formFieldsResponse.data = singleItem != null
        //                        ? new List<FormFieldsConfig> { singleItem }
        //                        : new List<FormFieldsConfig>();
        //                }
        //                else
        //                {
        //                    formFieldsResponse.data = new List<FormFieldsConfig>();
        //                }

        //                _logger.LogInformation("Successfully deserialized {Count} form fields",
        //                    formFieldsResponse.data.Count);
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.LogWarning(ex, "Failed to deserialize form fields data. JSON: {Json}", formFieldsResponse);
        //                formFieldsResponse.data = new List<FormFieldsConfig>();
        //                formFieldsResponse.success = false;
        //                formFieldsResponse.errorMessage = $"Failed to deserialize form fields data: {ex.Message}";
        //            }
        //        }

        //        _logger.LogInformation("Successfully retrieved form fields from API");
        //        return formFieldsResponse;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Exception occurred while calling API");
        //        return new FormFieldsResponse
        //        {
        //            success = false,
        //            message = "An error occurred while calling the API",
        //            errorMessage = ex.Message,
        //            data = new List<FormFieldsConfig>()
        //        };
        //    }
        //}

        public async Task<FormFieldsResponse> GetAllFormFieldsAsync()
        {
            try
            {
                _logger.LogInformation("Calling API to get all form fields");

                var response = await _httpClient.GetAsync("/api/FormFields/getall");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    //var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    //List<FormFieldsConfig> fields = JsonSerializer.Deserialize<List<FormFieldsConfig>>(json, options);


                    var formFieldsResponse = new FormFieldsResponse
                    {
                        success = apiResponse?.success ?? false,
                        message = apiResponse?.message,
                        errorMessage = apiResponse?.errorMessage
                    };

                    // If we have data, deserialize it to List<FormFieldsConfig>
                    if (apiResponse?.success == true)
                    {
                        try
                        {
                            // Handle dynamic data - convert to JSON string first
                            var formFieldsJson = JsonSerializer.Serialize(apiResponse.data);
                            formFieldsResponse.data =
                                JsonSerializer.Deserialize<List<FormFieldsConfig>>(formFieldsJson, new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }) ?? new List<FormFieldsConfig>();

                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to deserialize form fields data. JSON: {Json}", formFieldsResponse);
                            formFieldsResponse.data = new List<FormFieldsConfig>();
                            formFieldsResponse.success = false;
                            formFieldsResponse.errorMessage = $"Failed to deserialize form fields data: {ex.Message}";
                        }
                    }

                    _logger.LogInformation("Successfully retrieved form fields from API");
                    return formFieldsResponse;
                }
                else
                {
                    _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
                    return new FormFieldsResponse
                    {
                        success = false,
                        message = "API call failed",
                        errorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}",
                        data = new List<FormFieldsConfig>()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling API");
                return new FormFieldsResponse
                {
                    success = false,
                    message = "An error occurred while calling the API",
                    errorMessage = $"Exception: {ex.GetType().Name} - {ex.Message}",
                    data = new List<FormFieldsConfig>()
                };
            }
        }

        //public async Task<DropdownResponse> GetDropdownvaluesAsync()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Calling API to get provider types");

        //        var response = await _httpClient.GetAsync("/api/FormFields/getdropdownvalues");

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var jsonContent = await response.Content.ReadAsStringAsync();
        //            var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(jsonContent, new JsonSerializerOptions
        //            {
        //                PropertyNameCaseInsensitive = true
        //            });

        //            var dropdownResponse = new DropdownResponse
        //            {
        //                success = apiResponse?.success ?? false,
        //                message = apiResponse?.message,
        //                errorMessage = apiResponse?.errorMessage
        //            };

        //            if (apiResponse?.success == true && apiResponse.data != null)
        //            {
        //                try
        //                {
        //                    if (apiResponse.data != null)
        //                    {
        //                        var dropdownJson = JsonSerializer.Serialize(apiResponse.data);
        //                        var formFieldsDropdowns = JsonSerializer.Deserialize<List<FormFieldsDropdown>>(dropdownJson, new JsonSerializerOptions
        //                        {
        //                            PropertyNameCaseInsensitive = true
        //                        }) ?? new List<FormFieldsDropdown>();
                                
        //                        // Convert FormFieldsDropdown to DropdownOption
        //                        var dropdownOptions = new List<DropdownOption>();
        //                        foreach (var fd in formFieldsDropdowns)
        //                        {
        //                            dropdownOptions.Add(new DropdownOption
        //                            {
        //                                Value = fd.Value ?? string.Empty,
        //                                Text = fd.Name ?? string.Empty,
        //                                FieldId = fd.FieldId,
        //                                FieldName = fd.FieldName ?? string.Empty,
        //                                FieldType = fd.FieldType ?? string.Empty,
        //                                Placeholder = fd.Placeholder,
        //                                IsRequired = fd.IsRequired
        //                            });
        //                        }
        //                        dropdownResponse.data = dropdownOptions;
                                
        //                        // Handle hide/show data
        //                        if (apiResponse.hsdata != null)
        //                        {
        //                            dropdownResponse.hsdata = apiResponse.hsdata;
        //                        }
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    _logger.LogWarning(ex, "Failed to deserialize dropdown data");
        //                    dropdownResponse.data = new List<DropdownOption>();
        //                    dropdownResponse.success = false;
        //                    dropdownResponse.errorMessage = "Failed to deserialize dropdown data";
        //                }
        //            }

        //            _logger.LogInformation("Successfully retrieved provider types from API");
        //            return dropdownResponse;
        //        }
        //        else
        //        {
        //            _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
        //            return new DropdownResponse
        //            {
        //                success = false,
        //                message = "API call failed",
        //                errorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}",
        //                data = new List<DropdownOption>()
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Exception occurred while calling API for provider types");
        //        return new DropdownResponse
        //        {
        //            success = false,
        //            message = "An error occurred while calling the API",
        //            errorMessage = ex.Message,
        //            data = new List<DropdownOption>()
        //        };
        //    }
        //}
        public async Task<DropdownResponse> GetDropdownvaluesAsync()
        {
            try
            {
                _logger.LogInformation("Calling API to get provider types");

                var response = await _httpClient.GetAsync("/api/FormFields/getdropdownvalues");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var dropdownResponse = new DropdownResponse
                    {
                        success = apiResponse?.success ?? false,
                        message = apiResponse?.message,
                        errorMessage = apiResponse?.errorMessage
                    };

                    if (apiResponse?.success == true && apiResponse.data.ValueKind != null)
                    {
                        try
                        {
                            var dropdownJson = JsonSerializer.Serialize(apiResponse.data);
                            var formFieldsDropdowns = JsonSerializer.Deserialize<List<FormFieldsDropdown>>(dropdownJson, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            }) ?? new List<FormFieldsDropdown>();

                            // Convert FormFieldsDropdown to DropdownOption
                            var dropdownOptions = new List<DropdownOption>();
                            foreach (var fd in formFieldsDropdowns)
                            {
                                dropdownOptions.Add(new DropdownOption
                                {
                                    Value = fd.Value ?? string.Empty,
                                    Name = fd.Name ?? string.Empty,
                                    OptionId = fd.OptionId,
                                    FieldId = fd.FieldId,
                                    FieldName = fd.FieldName ?? string.Empty,
                                    FieldType = fd.FieldType ?? string.Empty,
                                    Placeholder = fd.Placeholder,
                                    IsRequired = fd.IsRequired
                                });
                            }

                            dropdownResponse.data = dropdownOptions;

                            // Handle hide/show data
                            if (apiResponse.hsdata.ValueKind != JsonValueKind.Undefined &&
                                apiResponse.hsdata.ValueKind != JsonValueKind.Null)
                            {
                                try
                                {
                                    var hsdataJson = apiResponse.hsdata.GetRawText();
                                    dropdownResponse.hsdata = JsonSerializer.Deserialize<List<HideShowValue>>(hsdataJson, new JsonSerializerOptions
                                    {
                                        PropertyNameCaseInsensitive = true
                                    });
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogWarning(ex, "Failed to deserialize hide/show data");
                                    dropdownResponse.hsdata = new List<HideShowValue>();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to deserialize dropdown data");
                            dropdownResponse.data = new List<DropdownOption>();
                            dropdownResponse.success = false;
                            dropdownResponse.errorMessage = "Failed to deserialize dropdown data";
                        }
                    }

                    _logger.LogInformation("Successfully retrieved provider types from API");
                    return dropdownResponse;
                }
                else
                {
                    _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
                    return new DropdownResponse
                    {
                        success = false,
                        message = "API call failed",
                        errorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}",
                        data = new List<DropdownOption>()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling API for provider types");
                return new DropdownResponse
                {
                    success = false,
                    message = "An error occurred while calling the API",
                    errorMessage = ex.Message,
                    data = new List<DropdownOption>()
                };
            }
        }

        public async Task<DropdownResponse> GetOutcomesAsync()
        {
            try
            {
                _logger.LogInformation("Calling API to get outcomes");

                var response = await _httpClient.GetAsync("/api/FormFields/outcomes");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var dropdownResponse = new DropdownResponse
                    {
                        success = apiResponse?.success ?? false,
                        message = apiResponse?.message,
                        errorMessage = apiResponse?.errorMessage
                    };

                    if (apiResponse?.success == true && apiResponse.data != null)
                    {
                        try
                        {
                            if (apiResponse.data != null)
                            {
                                var dropdownJson = JsonSerializer.Serialize(apiResponse.data);
                                dropdownResponse.data = JsonSerializer.Deserialize<List<DropdownOption>>(dropdownJson, new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }) ?? new List<DropdownOption>();
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to deserialize outcomes data");
                            dropdownResponse.data = new List<DropdownOption>();
                            dropdownResponse.success = false;
                            dropdownResponse.errorMessage = "Failed to deserialize outcomes data";
                        }
                    }

                    _logger.LogInformation("Successfully retrieved outcomes from API");
                    return dropdownResponse;
                }
                else
                {
                    _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
                    return new DropdownResponse
                    {
                        success = false,
                        message = "API call failed",
                        errorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}",
                        data = new List<DropdownOption>()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling API for outcomes");
                return new DropdownResponse
                {
                    success = false,
                    message = "An error occurred while calling the API",
                    errorMessage = ex.Message,
                    data = new List<DropdownOption>()
                };
            }
        }

        public async Task<DropdownResponse> GetStatesAsync()
        {
            try
            {
                _logger.LogInformation("Calling API to get states");

                var response = await _httpClient.GetAsync("/api/FormFields/states");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    var dropdownResponse = new DropdownResponse
                    {
                        success = apiResponse?.success ?? false,
                        message = apiResponse?.message,
                        errorMessage = apiResponse?.errorMessage
                    };

                    if (apiResponse?.success == true && apiResponse.data != null)
                    {
                        try
                        {
                            if (apiResponse.data != null)
                            {
                                var dropdownJson = JsonSerializer.Serialize(apiResponse.data);
                                dropdownResponse.data = JsonSerializer.Deserialize<List<DropdownOption>>(dropdownJson, new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                }) ?? new List<DropdownOption>();
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to deserialize states data");
                            dropdownResponse.data = new List<DropdownOption>();
                            dropdownResponse.success = false;
                            dropdownResponse.errorMessage = "Failed to deserialize states data";
                        }
                    }

                    _logger.LogInformation("Successfully retrieved states from API");
                    return dropdownResponse;
                }
                else
                {
                    _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
                    return new DropdownResponse
                    {
                        success = false,
                        message = "API call failed",
                        errorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}",
                        data = new List<DropdownOption>()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling API for states");
                return new DropdownResponse
                {
                    success = false,
                    message = "An error occurred while calling the API",
                    errorMessage = ex.Message,
                    data = new List<DropdownOption>()
                };
            }
        }

        public async Task<FormSubmissionResponse> SubmitFormDataAsync(FormSubmissionRequest submissionRequest)
        {
            try
            {
                _logger.LogInformation("Calling API to submit form data");

                var jsonContent = JsonSerializer.Serialize(submissionRequest, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/FormFields/submitform", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<GlobalResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return new FormSubmissionResponse
                    {
                        Success = apiResponse?.success ?? false,
                        Message = apiResponse?.message,
                        ErrorMessage = apiResponse?.errorMessage,
                        Data = apiResponse?.data
                    };
                }
                else
                {
                    _logger.LogError("API call failed with status: {StatusCode}", response.StatusCode);
                    return new FormSubmissionResponse
                    {
                        Success = false,
                        Message = "API call failed",
                        ErrorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while calling API to submit form data");
                return new FormSubmissionResponse
                {
                    Success = false,
                    Message = "An error occurred while calling the API",
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
