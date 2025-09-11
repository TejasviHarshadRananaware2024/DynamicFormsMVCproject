using Assignment_Sagity.Core.BaseModel;
using Assignment_Sagity.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Sagity.Core.IRepository
{
    public interface IFormsFieldsConfigRepository
    {
        Task<GlobalResponse> GetAllAsync();
        Task<GlobalResponse> GetDropDownValues();
        Task<GlobalResponse> SubmitFormDataAsync(FormSubmissionRequest submissionRequest);
    }
}
