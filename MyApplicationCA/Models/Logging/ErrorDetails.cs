using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApplicationCA.Contracts.Exceptions
{
    public class ErrorDetails
    {
        public string Title { get; set; }
        public int StatusCode { get; set; }
        public string ErrorMessage { get; set; }
        public string? Instance { get; set; }        // request path
        public string? TraceId { get; set; }         // correlation ID for debugging
    }
}
