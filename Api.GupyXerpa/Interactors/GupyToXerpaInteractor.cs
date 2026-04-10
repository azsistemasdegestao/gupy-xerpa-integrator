using Api.GupyXerpa.Payloads.Gupy;
using Api.GupyXerpa.Payloads.Xerpa;
using Api.GupyXerpa.Providers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Interactors
{
    public class GupyToXerpaInteractor : IInteractor
    {
        private IGupyProvider gupy;
        private IXerpaProvider xerpa;

        public GupyToXerpaInteractor([FromServices] IGupyProvider gupyProvider, IXerpaProvider xerpaProvider)
        {
            gupy = gupyProvider;
            xerpa = xerpaProvider;
        }

        public async Task<bool> executeAsync(CandidateHired candidateHired)
        {

            var infJob = await gupy.GupyConexaoAPIAndGetJobs(candidateHired.data.job.id.ToString(), candidateHired.data.application.id.ToString());
            var customFields = infJob.results.First().customFields;

            var numerosCNPJ = xerpa.RetornarCustomFieldsInformeMatrizCNPJLimpo(customFields);
            var nomeCPNJ = xerpa.RetornarCustomFieldsInformeMatrizBaseUnidade(customFields);
            var cnpj = await xerpa.GetCnpj(numerosCNPJ);
            if (cnpj == null)
            {
                cnpj = await xerpa.CreateCnpj(numerosCNPJ, nomeCPNJ, nomeCPNJ);
            }

            var salary = candidateHired.data.application.salary.value.ToString();

            var informacoesDepartamento = xerpa.RetornarCustomFieldsCentroDeCusto(customFields);
            var department = await xerpa.GetDepartment(informacoesDepartamento);
            if (department == null)
            {
                department = await xerpa.CreateDepartment(informacoesDepartamento);
            }

            var informacoesFuncao = xerpa.RetornarCustomFieldsFuncao(customFields);
            var position = await xerpa.GetPosition(informacoesFuncao);
            if (position == null)
            {
                position = await xerpa.CreatePosition(informacoesFuncao, informacoesFuncao); // funcao e nivel
            }

            var businessUnit = await xerpa.GetBusinessUnit(nomeCPNJ);
            if (businessUnit == null)
            {
                businessUnit = await xerpa.CreateBusinessUnit(nomeCPNJ);
            }

            var informacaoOffice = xerpa.RetornarCustomFieldsInformeMatrizBaseUnidade(customFields);
            var office = await xerpa.GetOffice(informacaoOffice);
            if (office == null)
            {
                office = new Office { name = "", id = "" }; //xerpa.CreateOffice(name,cityId,number,zipcode,address1,address2,addrtype,district) //nao encontrada no gupy
            }

            var informacaoWorkload = xerpa.RetornarCustomFieldsTurno(customFields);
            var workload = await xerpa.GetCostCenter(informacaoWorkload);
            if (workload == null)
            {
                workload = await xerpa.CreateCostCenter(informacaoWorkload);
            }

            var employmentContract = xerpa.RetornoEmploymentContractFilter(infJob.results.First().type);

            var employee = await xerpa.CreateEmployee(employmentContract, candidateHired.data.candidate.name, candidateHired.data.candidate.email, candidateHired.data.application.hiringDate.ToString(), candidateHired.data.application.hiringDate.ToString());
            var employeeComplete = await xerpa.UpdateEmployee(employee.id, cnpj.id, cnpj.id, salary, department.id, position.id, businessUnit.id, office.id, workload.id);

            if (employeeComplete == null)
            {
                return false;
            }
            else return true;
        }
    }
}
