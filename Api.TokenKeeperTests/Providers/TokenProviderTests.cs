using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using GraphQL;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Api.TokenKeeper.Providers.Tests
{
    [TestClass()]
    public class TokenProviderTests
    {
        private object v = "INTERMITTENT";

        [TestMethod()]
        public void TesteFiltro()
        {
            var teste = "Estampagem Alumínio - 10500229";
            var teste2 = teste.Split(" - ");
            Console.WriteLine(teste2[1]+"-"+teste2[0]);
        }

        [TestMethod()]
        public async Task GupyTesteConexaoAPIAndGet()
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "YOUR_GUPY_TOKEN_HERE");
            //var result = JsonConvert.DeserializeObject<Jobs>(await client.GetStringAsync("https://api.gupy.io/api/v1/jobs"));
            Jobs jobs = null;
            var jobID = "183300";
            var aplicationID = "22971768";

            var jobsRet = await client.GetStringAsync(string.Format("https://api.gupy.io/api/v1/jobs?id={0}&fields=type%2CcustomFields", jobID));
            // var jobsRet = await client.GetStringAsync(string.Format("https://api.gupy.io/api/v1/jobs/{0}/applications?id={1}&fields=all", jobID, aplicationID));
            jobs = JsonConvert.DeserializeObject<Jobs>(jobsRet);

            foreach (var item in jobs.results)
            {
                Console.WriteLine(item.type);
            }
        }

        public string RetornarCustomFieldsInformeMatriz(CustomFields[] listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Informe a Matriz/Filial da vaga").First();
            return retorno.value;
        }

        public string RetornarCustomFieldsCentroDeCusto(CustomFields[] listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Centro de Custo").First();
            return retorno.value; 
        }
        public string RetornarCustomFieldsFuncao(CustomFields[] listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Função").First();
            return retorno.value; 
        }

        public string RetornarCustomFieldsTurno(CustomFields[] listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Turno").First();
            return retorno.value;
        }

        public class CustomFields
        {
            public string id { get; set; }
            public string label { get; set; }
            public string value { get; set; }
        }

        public class Jobs
        {
            public List<ResultsJobs> results { get; set; }
        }

        public class ResultsJobs
        {
            public string type { get; set; }
            public List<CustomFields> customFields { get; set; }
        }

        //--

        public class input
        {
            public int companyId { get; set; }
            public List<profiler> profiles { get; set; }
        }

        public class profiler
        {
            public string employmentContract { get; set; }
            public string name { get; set; }
            public string username { get; set; }
            public string admissionDate { get; set; }
            public string documentLimitDate { get; set; }
        }

        [TestMethod()]
        public async Task XerpaTesteConexaoAPIAndGet()
        {
            var graphQLOptions = new GraphQLHttpClientOptions
            {
                EndPoint = new Uri("https://your_endpoint.com/output")
            };
            var graphQLClient = new GraphQLHttpClient("https://sandbox.xerpa.com.br/api/g", new NewtonsoftJsonSerializer());
            graphQLClient.HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "YOUR_XERPA_TOKEN_HERE");




            var msg = new GraphQLRequest
            {
                Query = @"mutation ($input: InviteInput!) {
                          inviteProfiles(input: $input) {
                            id
                          }
                        }"
            };


            var profiles = new List<profiler>() { new profiler { employmentContract = "CLT", name = "Test Employee", username = "test@example.com", admissionDate = "2027-10-10", documentLimitDate = "2027-10-05" } };
            var input2 = new input
            {
                companyId = 0, // replace with your company ID
                profiles = profiles
            };

            msg.Variables = new
            {
                input = input2
            };

            var graphQLResponse = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            Console.WriteLine(graphQLResponse.Data.ToString());
            if (graphQLResponse.Errors != null) { 
            foreach (var item in graphQLResponse.Errors)
            {
                Console.WriteLine(item.Message);
            }
            }

            //using var client = new HttpClient();
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "YOUR_GUPY_TOKEN_HERE");
            ////var result = JsonConvert.DeserializeObject<Jobs>(await client.GetStringAsync("https://api.gupy.io/api/v1/jobs"));
            //Jobs jobs = null;
            //var jobsRet = await client.GetStringAsync("https://api.gupy.io/api/v1/jobs");

            //jobs = JsonConvert.DeserializeObject<Jobs>(jobsRet);

            //foreach (var item in jobs.results)
            //{
            //    Console.WriteLine(item.name);
            //}
        }

        public GraphQLRequest XerpaPrimeiroTesteCompanyID()
        {
            var msg = new GraphQLRequest
            {
                Query = @"query {
                          company(id: 0) {
                            guid
                            }
                          }" // replace 0 with your company ID
            };
            return msg;
        }

        public GraphQLRequest XerpaRegimeDeContratação()
        {
            var msg = new GraphQLRequest
            {
                Query = @"query{
                          enumDescriptions      {
                            employmentContract  {
                              label
                              name
                              value
                            }
                          }
                        }"
            };
            return msg;
        }
    }
}