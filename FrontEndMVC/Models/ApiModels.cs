using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FrontEndMVC.Models
{
    public class GlobalResponse
    {
        public bool success { get; set; } = true;
        public string? message { get; set; }
        public string? errorMessage { get; set; } = null;
        public dynamic data { get; set; }
        public dynamic? hsdata { get; set; }
    }

    public class FormFieldsResponse
    {
        public bool success { get; set; } = true;
        public string? message { get; set; }
        public string? errorMessage { get; set; } = null;
        public List<FormFieldsConfig> data { get; set; } = new List<FormFieldsConfig>();
    }

    public class FormFieldsConfig
    {
        [JsonPropertyName("fieldId")]
        public int FieldId { get; set; }
        
        [JsonPropertyName("formId")]
        public int FormId { get; set; }
        
        [JsonPropertyName("labelName")]
        public string LabelName { get; set; } = string.Empty;
        
        [JsonPropertyName("fieldName")]
        public string FieldName { get; set; } = string.Empty;
        
        [JsonPropertyName("fieldType")]
        public string FieldType { get; set; } = string.Empty;
        
        [JsonPropertyName("isRequired")]
        public bool IsRequired { get; set; }
        
        [JsonPropertyName("placeholder")]
        public string? Placeholder { get; set; }
        
        [JsonPropertyName("orderIndex")]
        public int OrderIndex { get; set; }
        [JsonPropertyName("cssClass")]
        public string? CssClass { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
        
        [JsonPropertyName("maxLength")]
        public int? MaxLength { get; set; }
    }

    public class DropdownOption
    {
        [JsonPropertyName("value")]
        public string Value { get; set; } = string.Empty;
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("optionId")]
        public int OptionId { get; set; }

        [JsonPropertyName("fieldId")]
        public int FieldId { get; set; }
        
        [JsonPropertyName("fieldName")]
        public string FieldName { get; set; } = string.Empty;
        
        [JsonPropertyName("fieldType")]
        public string FieldType { get; set; } = string.Empty;
        
        [JsonPropertyName("placeholder")]
        public string? Placeholder { get; set; }
        
        [JsonPropertyName("isRequired")]
        public bool? IsRequired { get; set; }
    }

    public class HideShowValue
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("optionId")]
        public int OptionId { get; set; }
        
        [JsonPropertyName("mappingId")]
        public int MappingId { get; set; }
        
        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
    }

    public class DropdownResponse
    {
        public bool success { get; set; } = true;
        public string? message { get; set; }
        public string? errorMessage { get; set; } = null;
        public List<DropdownOption> data { get; set; } = new List<DropdownOption>();
        public List<HideShowValue>? hsdata { get; set; }
    }
}
