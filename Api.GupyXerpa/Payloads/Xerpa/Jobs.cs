using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Payloads
{

    public class Jobs
    {
        public List<ResultsJobs> results { get; set; }
    }

    public class ResultsJobs
    {
        public string type { get; set; }
        public List<CustomFields> customFields { get; set; }
    }

    public class CustomFields
    {
        public string id { get; set; }
        public string label { get; set; }
        public string value { get; set; }
    }

}
