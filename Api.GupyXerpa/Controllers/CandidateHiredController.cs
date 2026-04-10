using Api.GupyXerpa.Interactors;
using Api.GupyXerpa.Payloads.Gupy;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Api.GupyXerpa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidateHiredController
    {
        private IInteractor interactor;

        public CandidateHiredController([FromServices] IInteractor interactor)
        {
            this.interactor = interactor;
        }

        [HttpPost]
        public ActionResult<bool> Post([FromBody] CandidateHired candidateHired)
        {
            var processedOk = interactor.executeAsync(candidateHired);
            return true;
        }
    }
}
