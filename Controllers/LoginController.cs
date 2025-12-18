using Microsoft.AspNetCore.Mvc;

namespace Projeto03.Controllers
{
    public class LoginController : Controller
    {
        //--------------------------------------------------------------------------------
        private readonly MariaDbService _db;
        public LoginController(MariaDbService db)
        {
            _db = db;
        }
        //-----------------------------------------------------------------------------------
        [HttpGet]
        public IActionResult LoginGuest()
        {
            int xpto = 1;
            string user = "guest";

            HttpContext.Session.SetInt32("xpto", xpto);
            HttpContext.Session.SetString("user", user);
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult NewAccount()
        {
            return View();
        }
        [HttpPost]
        public IActionResult NewAccount(string user, string pass, string confirmPass)
        {
            if (pass != confirmPass)
            {
                ViewBag.Erro = "As senhas não coincidem";
                return View();
            }

            if (_db.Sql.ExistUser(user))
            {
                ViewBag.Erro = "Nome de usuario ja existe";
                return View();
            }

            bool contaCriada = _db.Sql.CriarConta(user, pass);

            if (contaCriada)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Erro = "Erro ao criar conta.";
            return View();
        }
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string user, string pass)
        {
            var conta = _db.Sql.ValidarLogin(user, pass);
            if (conta != null)
            {
                HttpContext.Session.SetInt32("xpto", conta.Xpto);
                HttpContext.Session.SetString("user", conta.User);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Erro = "Usuário ou senha inválidos";
            return View();
        }
    }
}
