using System;
using System.Collections.Generic;

namespace Api.GupyXerpa.Payloads.Gupy
{
    public class Application
    {
        public int id { get; set; }
        public string vacancyCode { get; set; }
        public double score { get; set; }
        public PreHiringInformation preHiringInformation { get; set; }
        public List<string> tags { get; set; }
        public DateTime hiringDate { get; set; }
        public string hiringType { get; set; }
        public CurrentStep currentStep { get; set; }
        public Salary salary { get; set; }
    }


}
