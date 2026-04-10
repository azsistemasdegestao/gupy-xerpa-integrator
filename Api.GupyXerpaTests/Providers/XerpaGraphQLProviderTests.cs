using Microsoft.VisualStudio.TestTools.UnitTesting;
using Api.GupyXerpa.Providers;
using Api.TokenKeeper.Models;
using Api.TokenKeeper.Payloads;
using Api.TokenKeeper.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Api.GupyXerpa.Providers.Tests
{
    class FakeTokenProvider : ITokenProvider
    {
        public Token GetByName(TokenApi tokenName) => new Token { type = tokenName, token = "fake-token", companyId = 0 };
        public Token Update(TokenPayload token) => throw new NotImplementedException();
    }

    [TestClass()]
    public class XerpaGraphQLProviderTests
    {
        private readonly FakeTokenProvider _fakeTokenProvider = new FakeTokenProvider();

        [TestMethod()]
        public async Task GetBusinessUnitTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.GetBusinessUnit("UnidadeDeNegocioTeste--1");

        }

        [TestMethod()]
        public async Task GetCnpjTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.GetCnpj("00000000000000");
        }

        [TestMethod()]
        public async Task GetCostCenterTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.GetCostCenter("Padrão 8 - 17");
        }

        [TestMethod()]
        public async Task GetDepartmentTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.GetDepartment("DepartamentoTeste01");
        }

        [TestMethod()]
        public async Task GetOfficeTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.GetOffice("EscritorioTeste1");
        }

        [TestMethod()]
        public async Task GetPositionTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.GetPosition("Cargoteste1");
        }

        [TestMethod()]
        public async Task CreatePositionTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.CreatePosition("TesteNamePosition", "TesteNameLevel");
        }

        [TestMethod()]
        public async Task CreateDepartmentTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.CreateDepartment("TesteDepartment");
        }

        [TestMethod()]
        public async Task CreateCnpjTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.CreateCnpj("00000000000000", "testenameCNPJ", "testeLegalnameCNPJ");
        }

        [TestMethod()]
        public async Task CreateBusinessUnitTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.CreateBusinessUnit("testeName");

        }

        [TestMethod()]
        public async Task CreateCostCenterTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.CreateCostCenter("testeName");
        }

        [TestMethod()]
        public async Task CreateEmployeeTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);
            var data = DateTime.Now.ToString("yyyy'-'MM'-'dd");

            await x.CreateEmployee("FIXED_TERM_CONTRACT", "nameTeste", "email@teste.com", data, "2027-10-10");
        }

        [TestMethod()]
        public async Task UpdateEmployeeTest()
        {
            var x = new XerpaGraphQLProvider(_fakeTokenProvider);

            await x.UpdateEmployee("25875", "128", "128", "2500", "98688",
            "28643", "1460", "190", "46139");
        }
    }
}