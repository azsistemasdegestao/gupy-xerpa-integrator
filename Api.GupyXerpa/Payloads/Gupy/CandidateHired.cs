using System;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Payloads.Gupy
{

    public class CandidateHired
    {
        public string companyName { get; set; }
        public string id { get; set; }
        public string Event { get; set; }
        public DateTime date { get; set; }
        public Data data { get; set; }
    }

}
