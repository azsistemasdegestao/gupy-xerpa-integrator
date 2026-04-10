using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.TokenKeeper.Models
{

    public enum TokenApi
    {
        Xerpa,
        Gupy
    }

    public class Token
    {
        public TokenApi type { get; set; }
        public string token { get; set; }
        public int? companyId { get; set; }
    }
}
