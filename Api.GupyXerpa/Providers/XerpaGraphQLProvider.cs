using Api.GupyXerpa.Payloads;
using Api.GupyXerpa.Payloads.Xerpa;
using Api.TokenKeeper.Providers;
using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Providers
{
    public class XerpaGraphQLProvider : IXerpaProvider
    {
        private readonly string companyId;
        private readonly GraphQLHttpClient graphQLClient;
        private readonly ITokenProvider _tokerProvider;

        public XerpaGraphQLProvider(ITokenProvider tokerProvider)
        {
            _tokerProvider = tokerProvider;

            var tokenXerpa = _tokerProvider.GetByName(TokenKeeper.Models.TokenApi.Xerpa);

            // irá vir do banco de dados
            var endpoint = "https://sandbox.xerpa.com.br/api/g";
            var authenticationScheme = "Bearer";
            var authenticationParam = tokenXerpa.token;
            companyId = tokenXerpa.companyId.ToString();

            graphQLClient = new GraphQLHttpClient(endpoint, new NewtonsoftJsonSerializer());
            graphQLClient.HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authenticationScheme, authenticationParam);
        }

        public async Task<BusinessUnit> CreateBusinessUnit(string name)
        {
            var query = @"mutation ($companyId: ID, $name: String!){
                        businessUnit(input: {
                        companyId: $companyId,
                        name: $name}) {
                            id,
                            name
                            }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, name });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var ret = ((Newtonsoft.Json.Linq.JObject)response.Data)["businessUnit"].ToObject<BusinessUnit>();
            return ret;
        }

        public async Task<CNPJ> CreateCnpj(string cnpj, string name, string legalName)
        {
            var query = @"mutation ($companyId: ID, $cnpj: Cnpj!, $name: String!, $legalName: String! ){
                        cnpjUpsert(input: {
                        companyId: $companyId,
                        cnpj: $cnpj,
                        name: $name,
                        legalName: $legalName}) {
                            id,
                            cnpj
                            }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, cnpj, name, legalName });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var ret = ((Newtonsoft.Json.Linq.JObject)response.Data)["cnpjUpsert"].ToObject<CNPJ>();
            return ret;
        }

        public async Task<CostCenter> CreateCostCenter(string name)
        {
            var query = @"mutation ($companyId: ID, $name: String!){
                        costCenter(input: {
                        companyId: $companyId,
                        name: $name}) {
                            id,
                            name
                            }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, name });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var ret = ((Newtonsoft.Json.Linq.JObject)response.Data)["costCenter"].ToObject<CostCenter>();
            return ret;
        }

        public async Task<Department> CreateDepartment(string nameDepartment)
        {
            var query = @"mutation ($companyId: ID, $nameDepartment: String!){
                        department(input: {
                        companyId: $companyId,
                        name: $nameDepartment}) {
                            id,
                            name
                            }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, nameDepartment });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var ret = ((Newtonsoft.Json.Linq.JObject)response.Data)["department"].ToObject<Department>();
            return ret;
        }

        public async Task<Employee> CreateEmployee(string employmentContract, string name, string email, string admissionDate, string documentLimitDate)
        {
            var query = @"mutation ($companyId: ID!, $employmentContract: EmploymentContract!, $name: String!,
                          $email: String!, $admissionDate: Date!, $documentLimitDate: Date!){
                          manualInviteProfiles(input:{
                           companyId: $companyId,
                          	profiles: [
                              {
                                employmentContract: $employmentContract,
                                name: $name,
                                username: $email,
                                admissionDate: $admissionDate,
                                documentLimitDate: $documentLimitDate
                              }
                            ]
                          }){
                            id,
                            name
                          }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, employmentContract, name, email, admissionDate, documentLimitDate });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["manualInviteProfiles"].ToObject<List<Employee>>();
            var ret = y.FirstOrDefault(p => p.name == name);
            return ret;
        }

        public async Task<Employee> UpdateEmployee(string profileId, string cnpjId, string payerCnpjId, string salary, string departmentId,
            string companyPositionId, string businessUnitId, string officeId, string workloadId)
        {
            var query = @"mutation ($profileId: ID!, $cnpjId: ID!, $payerCnpjId: ID!, $salary: Money, 
                         $departmentId: ID!, $companyPositionId: ID!, $positionLevelId: ID!, $businessUnitId: ID!,
                         $officeId: ID!, $workloadId: ID!){
                           profileContractUpdate(input:{
                             id: $profileId,
                             cnpjId: $cnpjId,
                             payerCnpjId: $payerCnpjId,
                             salaryPeriod: MONTH,
                             salary: $salary,
                             departmentId: $departmentId,
                             companyPositionId: $companyPositionId,
                             businessUnitId: $businessUnitId,
                             officeId: $officeId,
                             workloadId: $workloadId
                           }){
                             id,
                           	name
                           }
                         }";

            var msg = new GraphQLRequest(query, new { profileId, cnpjId, payerCnpjId, salary, departmentId, companyPositionId, businessUnitId, officeId, workloadId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var ret = ((Newtonsoft.Json.Linq.JObject)response.Data)["profileContractUpdate"].ToObject<Employee>();
            return ret;
        }

        public async Task<Office> CreateOffice(string name, string cityId, string number, string zipcode, string address1, string address2, string addrtype, string district)
        {
            var query = @"mutation ($companyId: ID, $name: String!, $cityId: ID!, $number: String!, $zipcode: String!, $address1: String!, $address2: String!, $addrtype: String!, $district: String! ){
                        office(input: {
                        companyId: $companyId,
                        name: $name,
                            address: {
                                cityId: $cityId,
                                number: $number,
                                zipcode: $zipcode,
                                address1: $address1,
                                address2: $address2,
                                addrtype: $addrtype,
                                district: $district
                            }
                        }) {
                            id,
                            name
                            }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, name, cityId, number, zipcode, address1, address2, addrtype, district });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var ret = ((Newtonsoft.Json.Linq.JObject)response.Data)["office"].ToObject<Office>();
            return ret;
        }

        public async Task<Position> CreatePosition(string namePosition, string nameLevel)
        {
            var query = @"mutation ($companyId: ID!, $namePosition: String!, $nameLevel: String!){
                            alterPositions(
                             companyId: $companyId,
                             positions: [{
                                name: $namePosition,
                                levels: {
                                    name: $nameLevel
                                }
                             }]
                            ){
                                positions{id, name}
                            }
                        }";

            var msg = new GraphQLRequest(query, new { companyId, namePosition, nameLevel });

            //msg.Variables = new
            //{
            //    name = nome
            //};

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["alterPositions"]["positions"].ToObject<List<Position>>();
            var ret = y.FirstOrDefault(p => p.name == namePosition);
            return ret;
        }

        public async Task<BusinessUnit> GetBusinessUnit(string name)
        {
            var query = @"query ($companyId: ID) {
                        company(id: $companyId) {
                            businessUnits {
                                id
                                name
                            }
                        }
                    }";

            var msg = new GraphQLRequest(query, new { companyId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["company"]["businessUnits"].ToObject<List<BusinessUnit>>();
            var ret = y.FirstOrDefault(p => p.name == name);
            return ret;
        }

        public async Task<CNPJ> GetCnpj(string cnpj)
        {
            var query = @"query ($companyId: ID) {
                        company(id: $companyId) {
                            cnpjs {
                              id
                              cnpj
                            }
                        }
                    }";

            var msg = new GraphQLRequest(query, new { companyId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["company"]["cnpjs"].ToObject<List<CNPJ>>();
            var ret = y.FirstOrDefault(p => p.cnpj == cnpj);
            return ret;
        }

        public async Task<CostCenter> GetCostCenter(string costCenter)
        {
            var query = @"query ($companyId: ID) {
                        company(id: $companyId) {
                            workloads {
                              id
                              name
                            }
                        }
                    }";

            var msg = new GraphQLRequest(query, new { companyId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["company"]["workloads"].ToObject<List<CostCenter>>();
            var ret = y.FirstOrDefault(p => p.name == costCenter);
            return ret;
        }

        public async Task<Department> GetDepartment(string department)
        {
            var query = @"query ($companyId: ID) {
                        company(id: $companyId) {
                            departments {
                              id
                              name
                            }
                        }
                    }";

            var msg = new GraphQLRequest(query, new { companyId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["company"]["departments"].ToObject<List<Department>>();
            var ret = y.FirstOrDefault(p => p.name == department);
            return ret;
        }

        public async Task<Office> GetOffice(string office)
        {
            var query = @"query ($companyId: ID) {
                        company(id: $companyId) {
                            offices {
                              id
                              name
                            }
                        }
                    }";

            var msg = new GraphQLRequest(query, new { companyId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["company"]["offices"].ToObject<List<Office>>();
            var ret = y.FirstOrDefault(p => p.name == office);
            return ret;
        }

        public async Task<Position> GetPosition(string position)
        {
            var query = @"query ($companyId: ID) {
                        company(id: $companyId) {
                            positions {
                              id
                              name
                            }
                        }
                    }";

            var msg = new GraphQLRequest(query, new { companyId });

            var response = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
            var y = ((Newtonsoft.Json.Linq.JObject)response.Data)["company"]["positions"].ToObject<List<Position>>();
            var ret = y.FirstOrDefault(p => p.name == position);
            return ret;
        }

        public string RetornoEmploymentContractFilter(string employmentContract)
        {
            if (employmentContract == "Aprendiz")
            {
                return "APPRENTICE";
            }
            else if (employmentContract == "Efetivo")
            {
                return "FIXED_TERM_CONTRACTION";
            }
            else if (employmentContract == "Estágio")
            {
                return "INTERN";
            }
            else if (employmentContract == "Pessoa Jurídica")
            {
                return "PJ";
            }
            else if (employmentContract == "Sócio")
            {
                return "PROLABORE";
            }
            else if (employmentContract == "Temporário")
            {
                return "TEMPORARY";
            }
            else if (employmentContract == "Voluntário")
            {
                return "VOLUNTEER";
            }
            else
                return "";
        }

        public string RetornarCustomFieldsInformeMatrizCNPJLimpo(List<CustomFields> listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Informe a Matriz/Filial da vaga").First();

            retorno.value = retorno.value.Replace("-Matriz", "").Replace("-Filial", "");
            var separarPeloCNPJ = retorno.value.Split("CNPJ");
            var CNPJLimpo = separarPeloCNPJ[1].Replace(".", "").Replace("-", "").Replace("/", "");

            return CNPJLimpo;
        }

        public string RetornarCustomFieldsInformeMatrizBaseUnidade(List<CustomFields> listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Informe a Matriz/Filial da vaga").First();

            retorno.value = retorno.value.Replace("-Matriz", "").Replace("-Filial", "");
            var separarPeloCNPJ = retorno.value.Split("CNPJ");
            return separarPeloCNPJ[0].Insert(4, " - ");
        }

        public string RetornarCustomFieldsCentroDeCusto(List<CustomFields> listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Centro de Custo").First();
            var separarFuncaoNumero = retorno.value.Split(" - ");
            return separarFuncaoNumero[1] + "-" + separarFuncaoNumero[0];
        }
        public string RetornarCustomFieldsFuncao(List<CustomFields> listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Função").First();
            return retorno.value;
        }

        public string RetornarCustomFieldsTurno(List<CustomFields> listOfCustomFields)
        {
            var retorno = listOfCustomFields.Where(g => g.label == "Turno").First();
            return retorno.value;
        }
    }
}
