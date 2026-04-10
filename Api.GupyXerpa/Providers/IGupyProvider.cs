using Api.GupyXerpa.Payloads;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Providers
{
    public interface IGupyProvider
    {
        //METODOS DE BUSCA GUPY
        Task<Jobs> GupyConexaoAPIAndGetJobs(string jobID, string aplicationID);
    }
}
