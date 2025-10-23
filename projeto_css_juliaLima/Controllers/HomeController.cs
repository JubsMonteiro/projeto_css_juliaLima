using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using projeto_css_juliaLima.Models;
using MySql.Data.MySqlClient;
using System.Transactions;
namespace projeto_css_juliaLima.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(string modelo, string marca, int ano, double preco, int id)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "Os campos não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=concessionaria;Uid=root;Pwd=123456;";
            string query = "INSERT INTO carro (modelo, marca, ano, preco) VALUES (@modelo, @marca, @ano, @preco);";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Carro cadastrado com sucesso!"
                    : "Ocorreu um erro e o carro não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }

        public IActionResult Atualizar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Atualizar(string modelo, string marca, int ano, double preco, int id)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "Os campos não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=concessionaria;Uid=root;Pwd=123456;";
            string query = "UPDATE carro SET modelo = @modelo, marca = @marca, ano = @ano, preco = @preco WHERE id = @id;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);
                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Carro atualizado com sucesso!"
                    : "Ocorreu um erro e o carro não foi atualizado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
        public IActionResult Excluir()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Excluir(int id)
        {
            string connectionString = "Server=localhost;Database=concessionaria;Uid=root;Pwd=123456;";
            string query = "DELETE FROM carro WHERE id = @id";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                int LinhasAfetadas = command.ExecuteNonQuery();


                ViewData["Message"] = LinhasAfetadas > 0
                ? " O carro registrado foi Deletado com sucesso!"
                : "Ocorreu um erro e o carro registrado não foi Deletado";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        public IActionResult Consultar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Consultar(int id)
        {
            string connectionString = "Server=localhost;Database=concessionaria;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM carro WHERE id = @id;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Modelo encontrado!";
                    ViewData["ModeloEncontrado"] = reader["modelo"].ToString();
                    ViewData["Message"] = "Marca encontrado!";
                    ViewData["MarcaEncontrado"] = reader["marca"].ToString();
                    ViewData["Message"] = "Ano encontrado!";
                    ViewData["AnoEncontrado"] = reader["ano"].ToString();
                    ViewData["Message"] = "Preco encontrado!";
                    ViewData["PrecoEncontrado"] = reader["preco"].ToString();
                }
                else
                {
                    ViewData["Message"] = "Dados não encontrados.";
                }
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }

            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
