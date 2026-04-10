using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Payloads
{
    public class InputIniciarProfileXerpa
    {
        public int companyId { get; set; }
        public List<Profiler> profiles { get; set; }
    }

    public class Profiler
    {
        public string employmentContract { get; set; }
        public string name { get; set; }
        public string username { get; set; }
        public string admissionDate { get; set; }
        public string documentLimitDate { get; set; }
    }
}
