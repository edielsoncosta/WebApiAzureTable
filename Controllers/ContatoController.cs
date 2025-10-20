using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using WebApiAzureTable.Models;

namespace WebApiAzureTable.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly string _tableName;

        public ContatoController(IConfiguration configuration)
        {
            _connectionString = configuration.GetValue<string>("SAConnectionString");
            _tableName = configuration.GetValue<string>("AzureTableName");
        }

        private TableClient GetTableClient()
        {
            var servicesClient = new TableServiceClient(_connectionString);
            var TableClient = servicesClient.GetTableClient(_tableName);

            TableClient.CreateIfNotExists();
            return TableClient;
        }

        [HttpPost("")]
        public IActionResult Criar(Contato contato)
        {
            var tableclient = GetTableClient();

            contato.RowKey = Guid.NewGuid().ToString();
            contato.PartitionKey = contato.RowKey;

            tableclient.UpsertEntity(contato);
            return Ok(contato);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(string id, Contato contato)
        {
            var tableclient = GetTableClient();
            var contatoTable = tableclient.GetEntity<Contato>(id, id).Value;

            contatoTable.Nome = contato.Nome;
            contatoTable.Email = contato.Email;
            contatoTable.Telefone = contato.Telefone;

            tableclient.UpsertEntity(contatoTable);
            return Ok();
        }

        [HttpGet("Listar")]
        public IActionResult ObterTodos()
        {
            var tableclient = GetTableClient();
            var contatos = tableclient.Query<Contato>().ToList();
            return Ok(contatos);
        }

        [HttpGet("ObterPorNome/{nome}")]
        public IActionResult ObterPorNome(string nome)
        {
            var tableclient = GetTableClient();
            var contatos = tableclient.Query<Contato>(x => x.Nome == nome).ToList();
            return Ok(contatos);
        }
        
        [HttpDelete("{id}")]
        public IActionResult Deletar(string id)
        {
            var tableclient = GetTableClient();
            tableclient.DeleteEntity(id, id);
            return NoContent();
        }
    }
}