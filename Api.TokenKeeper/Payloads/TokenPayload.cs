using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.TokenKeeper.Payloads
{
    public class TokenPayload
    {
        public string tokenName { get; set; }
        public string token { get; set; }
        public int? companyId { get; set; }
    }
}
