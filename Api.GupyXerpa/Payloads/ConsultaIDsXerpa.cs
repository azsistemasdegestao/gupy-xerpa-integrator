using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Payloads
{
    public class ConsultaIDsXerpa
    {
     public companyQuery company { get; set; }
    }

    public class companyQuery
    {
        public List<IdAndName> businessUnits { get; set; }
        public List<cnpjsClass> cnpjs { get; set; }
        public List<IdAndName> departments { get; set; }
        public List<IdAndName> offices { get; set; }
        public List<IdAndName> positions { get; set; }
        public List<IdAndName> workloads { get; set; }
    }

    public class IdAndName
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class cnpjsClass
    {
        public string id { get; set; }
        public string cnpj { get; set; }
    }
}
