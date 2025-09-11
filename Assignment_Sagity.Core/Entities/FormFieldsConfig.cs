using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Sagity.Core.Entities
{
    public class FormFieldsConfig
    {
        public int FieldId { get; set; }
        public int FormId { get; set; }
        public string LabelName { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string FieldType { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public string? Placeholder { get; set; }
        public int OrderIndex { get; set; }
        public string? CssClass { get; set; }
        public bool IsActive { get; set; }
        public string? Name { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public string? ModifiedBy { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        public int? MaxLength { get; set; }
    }

    public class FormFieldsConfigModel {
        public int FieldId { get; set; }
        public int FormId { get; set; }
        public string LabelName { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string FieldType { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public string? Placeholder { get; set; }
        public int OrderIndex { get; set; }
        public bool IsActive { get; set; }
        //public string? CreatedBy { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public string? ModifiedBy { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        public int? MaxLength { get; set; }
    }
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
    public class HideShowValues
    {

        public int Id { get; set; }
        public int OptionId { get; set; }
        public int MappingId { get; set; }
        //public string? Placeholder { get; set; }
        public bool IsActive { get; set; }
    }

    public class FormSubmission
    {
        public int SubmissionId { get; set; }
        public int FormId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string FieldValue { get; set; } = string.Empty;
        public DateTime SubmittedDate { get; set; }
        public string? SubmittedBy { get; set; }
    }

    public class FormSubmissionRequest
    {
        public int FormId { get; set; }
        public Dictionary<string, string> FormData { get; set; } = new Dictionary<string, string>();
        public string? SubmittedBy { get; set; }
    }
}
