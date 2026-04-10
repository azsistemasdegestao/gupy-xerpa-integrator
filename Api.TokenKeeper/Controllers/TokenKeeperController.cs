using Api.TokenKeeper.Models;
using Api.TokenKeeper.Payloads;
using Api.TokenKeeper.Providers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.TokenKeeper.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenKeeperController
    {
        private ITokenProvider tokenProvider;

        public TokenKeeperController([FromServices] ITokenProvider tokenProvider)
        {
            this.tokenProvider = tokenProvider;
        }

        [HttpPut]
        public ActionResult<Token> Put([FromBody] TokenPayload token)
        {
            Token tokenSaved = tokenProvider.Update(token);
            return tokenSaved;
        }
    }
}
