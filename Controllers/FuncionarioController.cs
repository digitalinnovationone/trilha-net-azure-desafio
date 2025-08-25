using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using TrilhaNetAzureDesafio.Context;
using TrilhaNetAzureDesafio.Models;

namespace TrilhaNetAzureDesafio.Controllers;

[ApiController]
[Route("[controller]")]
public class FuncionarioController : ControllerBase
{
    private readonly RHContext _context;
    private readonly string _connectionString;
    private readonly string _tableName;

    public FuncionarioController(RHContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetValue<string>("ConnectionStrings:SAConnectionString");
        _tableName = configuration.GetValue<string>("ConnectionStrings:AzureTableName");
    }

    private TableClient GetTableClient()
    {
        var serviceClient = new TableServiceClient(_connectionString);
        var tableClient = serviceClient.GetTableClient(_tableName);

        tableClient.CreateIfNotExists();
        return tableClient;
    }

    [HttpGet]
    public IActionResult ObterTodos()
    {
        var funcionarios = _context.Funcionarios.ToList();
        return Ok(funcionarios);
    }

    [HttpGet("{id}")]
    public IActionResult ObterPorId(int id)
    {
        var funcionario = _context.Funcionarios.Find(id);

        if (funcionario == null)
            return NotFound();

        return Ok(funcionario);
    }

    [HttpPost]
    public IActionResult Criar(Funcionario funcionario)
    {
        try
        {
            _context.Funcionarios.Add(funcionario);
            _context.SaveChanges();

            // Log apenas se o connection string não for para desenvolvimento
            if (!string.IsNullOrEmpty(_connectionString) && !_connectionString.Contains("UseDevelopmentStorage=true"))
            {
                try
                {
                    var tableClient = GetTableClient();
                    var funcionarioLog = new FuncionarioLog(funcionario, TipoAcao.Inclusao, funcionario.Departamento, Guid.NewGuid().ToString());
                    tableClient.UpsertEntity(funcionarioLog);
                }
                catch (Exception ex)
                {
                    // Log do erro mas não falha a operação principal
                    Console.WriteLine($"Erro ao salvar log: {ex.Message}");
                }
            }

            return CreatedAtAction(nameof(ObterPorId), new { id = funcionario.Id }, funcionario);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar funcionário: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Funcionario funcionario)
    {
        try
        {
            var funcionarioBanco = _context.Funcionarios.Find(id);

            if (funcionarioBanco == null)
                return NotFound();

            funcionarioBanco.Nome = funcionario.Nome;
            funcionarioBanco.Endereco = funcionario.Endereco;
            funcionarioBanco.Ramal = funcionario.Ramal;
            funcionarioBanco.EmailProfissional = funcionario.EmailProfissional;
            funcionarioBanco.Departamento = funcionario.Departamento;
            funcionarioBanco.Salario = funcionario.Salario;
            funcionarioBanco.DataAdmissao = funcionario.DataAdmissao;

            _context.Funcionarios.Update(funcionarioBanco);
            _context.SaveChanges();

            // Log apenas se o connection string não for para desenvolvimento
            if (!string.IsNullOrEmpty(_connectionString) && !_connectionString.Contains("UseDevelopmentStorage=true"))
            {
                try
                {
                    var tableClient = GetTableClient();
                    var funcionarioLog = new FuncionarioLog(funcionarioBanco, TipoAcao.Atualizacao, funcionarioBanco.Departamento, Guid.NewGuid().ToString());
                    tableClient.UpsertEntity(funcionarioLog);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao salvar log: {ex.Message}");
                }
            }

            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao atualizar funcionário: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Deletar(int id)
    {
        try
        {
            var funcionarioBanco = _context.Funcionarios.Find(id);

            if (funcionarioBanco == null)
                return NotFound();

            _context.Funcionarios.Remove(funcionarioBanco);
            _context.SaveChanges();

            // Log apenas se o connection string não for para desenvolvimento
            if (!string.IsNullOrEmpty(_connectionString) && !_connectionString.Contains("UseDevelopmentStorage=true"))
            {
                try
                {
                    var tableClient = GetTableClient();
                    var funcionarioLog = new FuncionarioLog(funcionarioBanco, TipoAcao.Remocao, funcionarioBanco.Departamento, Guid.NewGuid().ToString());
                    tableClient.UpsertEntity(funcionarioLog);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao salvar log: {ex.Message}");
                }
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao deletar funcionário: {ex.Message}");
        }
    }
}
