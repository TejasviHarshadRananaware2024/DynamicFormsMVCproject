using Assignment_Sagity.Core.BaseModel;
using Assignment_Sagity.Core.Entities;
using Assignment_Sagity.Core.IRepository;
using Assignment_Sagity.Data.DBHelper;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assignment_Sagity.Data.Repository
{
    public class FormsFieldsConfigRepository : IFormsFieldsConfigRepository
    {
        IRepositoryForms<FormFieldsConfig> _repository;
        public FormsFieldsConfigRepository(IRepositoryForms<FormFieldsConfig> repository)
        {
            _repository = repository;
        }

        public async Task<GlobalResponse> GetAllAsync()
        {
            GlobalResponse apiResponse = new();
            try
            {
                string procedurename = ProcedureDictionary.USP_GetFormsConfigData;
                var result = await _repository.ExecuteProcedureWithDatatable(procedurename);

                apiResponse.success = true;
                apiResponse.message = "Success";
                apiResponse.data = ConvertDataTableToFormFieldsConfigList(result);
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse.success = false;
                apiResponse.message = "Error retrieving data";
                apiResponse.errorMessage = ex.Message;
                return apiResponse;
            }
        }

        private List<FormFieldsConfig> ConvertDataTableToFormFieldsConfigList(DataTable dataTable)
        {
            var result = new List<FormFieldsConfig>();
            
            foreach (DataRow row in dataTable.Rows)
            {
                var formField = new FormFieldsConfig
                {
                    FieldId = Convert.ToInt32(row["FieldId"]),
                    FormId = Convert.ToInt32(row["FormId"]),
                    LabelName = row["LabelName"]?.ToString() ?? string.Empty,
                    FieldName = row["FieldName"]?.ToString() ?? string.Empty,
                    FieldType = row["FieldType"]?.ToString() ?? string.Empty,
                    IsRequired = Convert.ToBoolean(row["IsRequired"]),
                    Placeholder = row["Placeholder"]?.ToString(),
                    OrderIndex = Convert.ToInt32(row["OrderIndex"]),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    //CreatedBy = row["CreatedBy"]?.ToString(),
                    //CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                    //ModifiedBy = row["ModifiedBy"]?.ToString(),
                    //ModifiedDate = row["ModifiedDate"] == DBNull.Value ? null : Convert.ToDateTime(row["ModifiedDate"]),
                    MaxLength = row["MaxLength"] == DBNull.Value ? null : Convert.ToInt32(row["MaxLength"]),
                    CssClass = row["CssClass"]?.ToString() ?? string.Empty,
                    Name = row["Name"]?.ToString() ?? string.Empty,
                };
                result.Add(formField);
            }
            
            return result;
        }



        /// <summary>
        /// Converts DataTable to JSON-serializable object
        /// </summary>
        /// <param name="dataTable">The DataTable to convert</param>
        /// <returns>JSON-serializable object</returns>
        private static object ConvertDataTableToJson(DataTable dataTable)
        {
            var result = new
            {
                //TableName = dataTable.TableName,
                //RowCount = dataTable.Rows.Count,
                //Columns = dataTable.Columns.Cast<DataColumn>().Select(c => new
                //{
                //    ColumnName = c.ColumnName,
                //    DataType = c.DataType.Name,
                //    AllowDBNull = c.AllowDBNull
                //}).ToArray(),
                Data = dataTable.Rows.Cast<DataRow>().Select(row =>
                    dataTable.Columns.Cast<DataColumn>().ToDictionary(
                        col => col.ColumnName,
                        col => row[col] == DBNull.Value ? null : row[col]
                    )
                ).ToArray()
            };
            return result;
        }

        public async Task<GlobalResponse> GetDropDownValues()
        {
            GlobalResponse apiResponse = new();
            try
            {
                if (string.IsNullOrWhiteSpace(ProcedureDictionary.USP_GetDropdownValues))
                {
                    apiResponse.success = false;
                    apiResponse.message = "Stored procedure name is not configured.";
                    return apiResponse;
                }

                // Call repository
                var result = await _repository.ExecuteProcedureWithDataSetAsync(ProcedureDictionary.USP_GetDropdownValues);

                if (result == null || result.Tables.Count == 0)
                {
                    apiResponse.success = false;
                    apiResponse.message = "No data returned from procedure.";
                    return apiResponse;
                }

                // Safely read first table
                DataTable firstDataTable = result.Tables.Count > 0 ? result.Tables[0] : null;
                DataTable secondDataTable = result.Tables.Count > 1 ? result.Tables[1] : null;


                apiResponse.success = true;
                apiResponse.message = "Success";
                apiResponse.data = ConvertDataTableToFormFieldsDropdownList(firstDataTable);
                apiResponse.hsdata= ConvertDataTableToHideShowValuesList(secondDataTable);
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse.success = false;
                apiResponse.message = "Error retrieving data";
                apiResponse.errorMessage = ex.Message;
                return apiResponse;
            }
        }
        private List<FormFieldsDropdown> ConvertDataTableToFormFieldsDropdownList(DataTable dataTable)
        {
            var result = new List<FormFieldsDropdown>();

            foreach (DataRow row in dataTable.Rows)
            {
                var formField = new FormFieldsDropdown
                {
                    OptionId= row["OptionId"] == DBNull.Value ? 0 : Convert.ToInt32(row["OptionId"]),
                    FieldId = row["Id"] == DBNull.Value ? 0 : Convert.ToInt32(row["Id"]),
                    Name = row["Name"] == DBNull.Value ? string.Empty : row["Name"].ToString(),
                    Value = row["Value"] == DBNull.Value ? string.Empty : row["Value"].ToString(),
                    FieldName = row["FieldName"] == DBNull.Value ? string.Empty : row["FieldName"].ToString(),
                    FieldType = row["FieldType"] == DBNull.Value ? string.Empty : row["FieldType"].ToString(),
                    Placeholder = row["Placeholder"] == DBNull.Value ? string.Empty : row["Placeholder"].ToString(),
                    IsRequired = row["IsRequired"] == DBNull.Value ? false : Convert.ToBoolean(row["IsRequired"])
                };

                result.Add(formField);
            }

            return result;
        }

        private List<HideShowValues> ConvertDataTableToHideShowValuesList(DataTable dataTable)
        {
            var result = new List<HideShowValues>();

            foreach (DataRow row in dataTable.Rows)
            {
                var formField = new HideShowValues
                {
                    Id = Convert.ToInt32(row["Id"]),
                    OptionId = Convert.ToInt32(row["OptionId"]),
                    MappingId = Convert.ToInt32(row["MappingId"]),
                    //Value = Convert.ToString(row["Value"]),
                    //FieldName = Convert.ToString(row["FieldName"]),
                    //FieldType = Convert.ToString(row["FieldType"]),
                    //Placeholder = Convert.ToString(row["Placeholder"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])

                };
                result.Add(formField);
            }

            return result;
        }

        public async Task<GlobalResponse> SubmitFormDataAsync(FormSubmissionRequest submissionRequest)
        {
            GlobalResponse apiResponse = new();
            try
            {
                int totalRecordsInserted = 0;
                
                foreach (var fieldData in submissionRequest.FormData)
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@FormId", submissionRequest.FormId },
                        { "@FieldName", fieldData.Key },
                        { "@FieldValue", fieldData.Value ?? string.Empty },
                        { "@SubmittedBy", submissionRequest.SubmittedBy ?? "System" },
                        { "@SubmittedDate", DateTime.Now }
                    };

                    var result = await _repository.ExecuteProcedureWithParametersAsync(ProcedureDictionary.USP_SubmitFormData, parameters);
                    totalRecordsInserted += result;
                }

                apiResponse.success = true;
                apiResponse.message = $"Form submitted successfully. {totalRecordsInserted} records inserted.";
                apiResponse.data = totalRecordsInserted;
                return apiResponse;
            }
            catch (Exception ex)
            {
                apiResponse.success = false;
                apiResponse.message = "Error submitting form data";
                apiResponse.errorMessage = ex.Message;
                return apiResponse;
            }
        }
    }

}
