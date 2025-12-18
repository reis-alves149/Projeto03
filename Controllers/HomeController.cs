using Microsoft.AspNetCore.Mvc;
using Projeto03.Models;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

// Importante: importe o namespace onde está MariaDbService, ex:
// using Projeto03.Services;  (ajuste conforme seu projeto)

namespace Projeto03.Controllers
{
    public class HomeController : Controller
    {
        //-----------------SQL Services-------------------------------------------------------------------------------------------        
        private readonly ILogger<HomeController> _logger;
        private readonly MariaDbService _db;  // passo 4 - variável para o serviço

        // Injeção do MariaDbService no construtor
        public HomeController(ILogger<HomeController> logger, MariaDbService db)
        {
            _logger = logger;
            _db = db;
        }
        //----------------(END) SQL Services-------------------------------------------------------------------------------------------------------------
        //-----------------OPEN and Logic Pages---------------------------------------------------------------------------------------
        public IActionResult Index()
        {
            bool conectado = _db.TestarConexao();
            if (conectado)
                ViewBag.Mensagem = "Conectado ao banco MariaDB com sucesso!";
            else
                ViewBag.Mensagem = "Falha na conexão com o banco MariaDB.";
            

            var produtos = _db.Sql.ObterProdutos();
            var random = new Random();
            var randomProdutos = produtos.OrderBy(x => random.Next()).Take(9).ToList();
            return View(randomProdutos);
        }
        public IActionResult Marcas(string marca)
        {
            var produtos = _db.Sql.Produtos_Marcas(marca);

            return View(produtos);
        }
        public IActionResult Campanha()
        {
            var produtos_ativo = _db.Sql.Produtos_Marcas(null);

            var random = new Random();
            var randomProdutos = produtos_ativo.OrderBy(x => random.Next()).Take(3).ToList();
            return View(randomProdutos);
        }
        public IActionResult Info()
        {
            return View();
        }
        public IActionResult Usuarios()
        {
            string username = HttpContext.Session.GetString("user");
            int xpto = HttpContext.Session.GetInt32("xpto") ?? 0; // prevenção de null

            // Buscar dados do usuário no banco
            var contaData = _db.Sql.ObterUser(username, xpto); // retorna List<ContaData>

            // Passa os dados para a view
            return View(contaData);
        }

        [HttpGet]
        public IActionResult UserInfo(string username, int xpto)
        {
            var lista = _db.Sql.ObterUser(username, xpto);
            var contaData = lista.FirstOrDefault();

            if(contaData == null)
            {
                return NotFound("User not found");
            }

            return View(contaData);
        }

        [HttpPost]
        public IActionResult UserInfo(int id, string nome, string email, string phone, string CEP)
        {
            bool edtUser = _db.Sql.EditarUser(id, nome, email, phone, CEP);

            if (edtUser)
            {
                return RedirectToAction("Usuarios");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Produtos()
        {
            var produtos = _db.Sql.ObterProdutos();
            return View(produtos);
        }
       
        public IActionResult ViewProduto(int id)
        {
            Console.WriteLine("found id or not found id:",id);
            var produto = _db.Sql.VisualizarProduto(id);

            if(produto == null)
            {
                return RedirectToAction("Index");
            }
            return View(produto);
        }       
        public IActionResult RealizarCompra(int id, int quantidade)
        {
            int nova_qnt = quantidade - 1;
            string user = HttpContext.Session.GetString("user");

            bool compra = _db.Sql.Realizar_Compra(id, nova_qnt, user);

            if (compra)
            {
                return RedirectToAction("Compra");
            }

            return RedirectToAction("Index");
            
        }
        public IActionResult Compra()
        {
            return View();
        }
        //-----------------(END) OPEN and Logic Pages----------------------------------------------------------------------------------------------------
        
        //----------------Error VIEW------------------------------------------------------------------------------------
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        //------------------(END) Error VIEW---------------------------------------------------------------------------------------------------
    }
    
}
