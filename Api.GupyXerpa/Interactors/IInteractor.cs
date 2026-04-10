using Api.GupyXerpa.Payloads.Gupy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Interactors
{
    public interface IInteractor
    {
        Task<bool> executeAsync(CandidateHired candidateHired);
    }
}
