using Api.GupyXerpa.Payloads;
using Api.GupyXerpa.Payloads.Xerpa;
using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Providers
{
    public interface IXerpaProvider
    {
        Task<Employee> CreateEmployee(string employmentContract, string name, string email, string admissionDate, string documentLimitDate);
        Task<Employee> UpdateEmployee(string profileId, string cnpjId, string payerCnpjId, string salary, string departmentId,
            string companyPositionId, string businessUnitId, string officeId, string workloadId);
        Task<CNPJ> CreateCnpj(string cnpj, string name, string legalName);
        Task<Department> CreateDepartment(string name);
        Task<CostCenter> CreateCostCenter(string name);
        Task<Position> CreatePosition(string namePosition, string nameLevel);
        Task<Office> CreateOffice(string name, string cityId, string number, string zipcode, string address1, string address2, string addrtype, string district);
        Task<BusinessUnit> CreateBusinessUnit(string name);


        Task<CNPJ> GetCnpj(string cnpj);
        Task<Department> GetDepartment(string department);
        Task<CostCenter> GetCostCenter(string costCenter);
        Task<Position> GetPosition(string position);
        Task<Office> GetOffice(string office);
        Task<BusinessUnit> GetBusinessUnit(string businessUnit);

        string RetornoEmploymentContractFilter(string employmentContract);
        string RetornarCustomFieldsInformeMatrizCNPJLimpo(List<CustomFields> listOfCustomFields);
        string RetornarCustomFieldsInformeMatrizBaseUnidade(List<CustomFields> listOfCustomFields);
        string RetornarCustomFieldsCentroDeCusto(List<CustomFields> listOfCustomFields);
        string RetornarCustomFieldsFuncao(List<CustomFields> listOfCustomFields);
        string RetornarCustomFieldsTurno(List<CustomFields> listOfCustomFields);
    }
}
