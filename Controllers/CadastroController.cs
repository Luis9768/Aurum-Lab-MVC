

using AurumLab.Data;
using AurumLab.Models;
using Microsoft.AspNetCore.Mvc;
using Sistema_Login.Services;

namespace AurumLab.Controllers
{
    public class CadastroController: Controller
    {
        private readonly AppDbContext _context;

        public CadastroController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Criar(string nome, string email, string senha, string confirmar)
        {
            if(string.IsNullOrWhiteSpace(nome)|| 
                string.IsNullOrWhiteSpace(email)||
                string.IsNullOrWhiteSpace(senha)||
                string.IsNullOrWhiteSpace(confirmar))
            {
                ViewBag.Error = "Preencha todos os campos.";
                return View("Index");
            }
            if(senha != confirmar)
            {
                ViewBag.Error = "As senhas não conferem.";
                return View("Index");
            }

            //verifica de o e-mail já está cadastrado
            //Any() é parecido com o FirstOrDefault
            //Diferença: FirtsOrDefault traz o objeto por completo - ex: nome, foto
            //Any() - serve so para validar se existe esse e-mail
            if(_context.Usuarios.Any(usuario => usuario.Email == email))
            {
                //auxiliar usuario prcorre os usuarios procurando pelo e-mail até encontrar o e-mail igual ao digitado no input.
                ViewBag.Error = "E-mail já cadastrado";
                return View("Index");
            }
            byte[] hash = HashService.GerarHashBytes(senha);
            
            Usuario usuario = new Usuario
            {
                NomeCompleto = nome,
                Email  = email,
                Senha = hash,
                Foto = null,
                RegraId = 1
            };
            //salvar no banco
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            //redireciona para o login
            return RedirectToAction("Index","Login");
        }
    }
    
}