using Microsoft.AspNetCore.Mvc;
using Projeto03.Models;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

// Importante: importe o namespace onde está MariaDbService, ex:
// using Projeto03.Services;  (ajuste conforme seu projeto)

namespace Projeto03.Controllers
{
    public class AdmController : Controller
    {
        //-----------------SQL Services-------------------------------------------------------------------------------------------        
        private readonly ILogger<AdmController> _logger;
        private readonly MariaDbService _db;  // passo 4 - variável para o serviço

        // Injeção do MariaDbService no construtor
        public AdmController(ILogger<AdmController> logger, MariaDbService db)
        {
            _logger = logger;
            _db = db;
        }
        //----------------(END) SQL Services-------------------------------------------------------------------------------------------------------------
        //-----------------OPEN and Logic Pages---------------------------------------------------------------------------------------
        
        //---------------(USER)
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
        public IActionResult RemoverUsuario(int id)
        {
            Console.WriteLine(id);
            bool rmvUser = _db.Sql.Remover_User(id);

            if (rmvUser)
            {
                return RedirectToAction("Usuarios", "Home");
            }
            return RedirectToAction("Admin");
        }
        //---------------------------
        
        //---------------(PRODUTO)
        [HttpPost]
        public IActionResult AdicionarProduto(string nome, string marca, string valor, int quantidade, int garantia, int categoria)
        {
            double? valorDouble = Conversao.ConverterDouble(valor);
            if (!valorDouble.HasValue)
            {
                ViewBag.Erro = "Erro ao converter";
                return View();
            }
            double valorParse = valorDouble.Value;

            bool addProduto = _db.Sql.Adicionar_Produto(nome, marca, valorParse, quantidade, garantia, categoria);

            if (addProduto)
            {
                return RedirectToAction("Admin");
            }

            ViewBag.Erro = "Erro ao adicionar produto";
            return RedirectToAction("Admin");
        }
        public IActionResult RemoverProduto(int id)
        {
            bool remProduto = _db.Sql.Remover_Produto(id);

            if (remProduto)
            {
                return RedirectToAction("Admin");
            }

            ViewBag.Erro = "Erro ao remover produto";
            return View();
        }
        
        [HttpGet]
        public IActionResult EditarProduto(int id)
        {
            var produto = _db.Sql.ObterProdutos(id).FirstOrDefault();
            if (produto == null)
            {
                return NotFound($"Produto {id} não encontrado");
            }
            var categoria = _db.Sql.ObterCategoria();
            var garantia = _db.Sql.ObterGarantia();
            var viewModel = new EditarView
            {
                Produto = produto,
                Garantia = garantia,
                Categoria = categoria
            };
            ModelState.Clear();

            return View(viewModel);
        }
        
        [HttpPost]
        public IActionResult EditarProduto(EditarView model)
        {
            var p = model.Produto;

            double valorParse = Conversao.ConverterDouble(p.Valor);

            bool editar = _db.Sql.Editar_Produto(
                p.Id, p.Nome, p.Marca, valorParse, p.Quantidade, p.Id_garantia, p.Id_categoria
            );

            if (editar)
                return RedirectToAction("Admin");

            TempData["Erro"] = "Erro ao editar produto";
            return RedirectToAction("EditarProduto", new { id = p.Id });
        }
        //--------------------------------
        
        //--------------------(CAMPANHA)
        public IActionResult AdicionarCampanha(string nome, string marca, string duracao, int desconto, int categoria, int ativo)
        {
            bool addCampanha = _db.Sql.Adicionar_Campanha(nome, marca, duracao, desconto, categoria, ativo);

            if (addCampanha)
            {
                return RedirectToAction("Admin");
            }
            return RedirectToAction("Index","Home");
        }
        public IActionResult AtivarCampanha (int id, int ativo)
        {
            bool updateCampanha = _db.Sql.Ativar_Campanha(id,ativo);

            if (updateCampanha)
            {
                return RedirectToAction("Admin");
            }

            return RedirectToAction("Index","Home");
        }
        //--------------------------
        
        //------------------(CATEGORIA)
        public IActionResult AdicionarCategoria(string nome)
        {

            bool addCategoria = _db.Sql.Adicionar_Categoria(nome);
            if(addCategoria)
                return RedirectToAction("Admin");

            TempData["Erro"] = "Erro ao adiciona categoria";
            return RedirectToAction("Index", "Home");
        }
        public IActionResult RemoverCategoria(int id)
        {
            bool rmvCategoria = _db.Sql.Remover_Categoria(id);
            if(rmvCategoria)
                return RedirectToAction("Admin");
            
            TempData["Erro"] = "Erro ao remover categoria";
            return RedirectToAction("Index", "Home");
        }
        
        [HttpGet]
        public IActionResult EditarCategoria(int id, string nome)
        {
            var viewModel = new EditarCategoriaView
            {
                Id = id,
                Nome = nome
            };

            return View(viewModel);
        }
        
        [HttpPost]
        public IActionResult EditarCategoriaPOST(int id, string nome)
        {
            Console.WriteLine($"ID recebido: {id}");
            Console.WriteLine($"Nome recebido: {nome}");
            bool edtCategoria = _db.Sql.Editar_Categoria(id,nome);

            if (edtCategoria)
            {
                return RedirectToAction("Admin");
            }
            else
            {
                TempData["Erro"] = "Não foi possível atualizar a categoria.";
                return RedirectToAction("Index", "Home");
            }
        }
        //-----------------------------
        
        public IActionResult Admin()
        {
            var produtos = _db.Sql.ObterProdutos();
            var categoria = _db.Sql.ObterCategoria();
            var garantia = _db.Sql.ObterGarantia();
            var campanha = _db.Sql.Obter_Campanha();
            //Console.WriteLine("CAMPANHAS ENCONTRADAS: " + campanha.Count);

            var viewModel = new AdminView
            {
                Produtos = produtos,
                Categoria = categoria,
                Garantia = garantia,
                Campanha = campanha
            };
            return View(viewModel);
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
