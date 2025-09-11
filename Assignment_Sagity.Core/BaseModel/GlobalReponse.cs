using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Sagity.Core.BaseModel
{
    public class GlobalResponse
    {
        public bool success { get; set; } = true;
        public string? message { get; set; }
        public string? errorMessage { get; set; } = null;
        public dynamic data { get; set; }
        public dynamic? hsdata { get; set; }
    }
}
