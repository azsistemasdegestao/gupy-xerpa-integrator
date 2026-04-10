using Api.GupyXerpa.Payloads;
using Api.TokenKeeper.Providers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Providers
{
    public class GupyAPIProvider : IGupyProvider
    {
        private readonly ITokenProvider _tokerProvider;

        public GupyAPIProvider(ITokenProvider tokerProvider)
        {
            _tokerProvider = tokerProvider;
        }

        public async Task<Jobs> GupyConexaoAPIAndGetJobs(string jobID, string aplicationID)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _tokerProvider.GetByName(TokenKeeper.Models.TokenApi.Gupy).token);
            Jobs jobs = null;

            var jobsRet = await client.GetStringAsync(string.Format("https://api.gupy.io/api/v1/jobs?id={0}&fields=type%2CcustomFields", jobID));
            jobs = JsonConvert.DeserializeObject<Jobs>(jobsRet);

            return jobs;
        }
    }
}
