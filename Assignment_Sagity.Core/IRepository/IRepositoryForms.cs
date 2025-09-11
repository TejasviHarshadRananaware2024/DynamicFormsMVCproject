using Assignment_Sagity.Core.BaseModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Sagity.Core.IRepository
{
    public interface IRepositoryForms<TEntity> where TEntity : class
    {
        Task<DataTable> ExecuteProcedureWithDatatable(string procedurename);
        Task<DataSet> ExecuteProcedureWithDataSetAsync(string procedurename);
        Task<int> ExecuteProcedureWithParametersAsync(string procedureName, Dictionary<string, object> parameters);
    }
}
