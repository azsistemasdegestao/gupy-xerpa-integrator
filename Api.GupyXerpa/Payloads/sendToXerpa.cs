using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Payloads
{
    public class sendToXerpa
    {
        public string id { get; set; }
        public string cnpjId { get; set; }
        public string payerCnpjId { get; set; }
        public string salaryPeriod { get; set; }
        public string salary { get; set; }
        public string departmentId { get; set; }
        public string companyPositionId { get; set; }
        public string businessUnitId { get; set; }
        public string officeId { get; set; }
        public string workloadId { get; set; }
    }
}
