using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumLab.Data;
using AurumLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace AurumLab.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.IdUsuario == usuarioId);

            //Tipo Dispositivo Join + Agrupamento
            //consultar a tabela dispositivos atráves da ViewModel

            //SELECT * FROM Dispositivos
            var dispositivosPorTipo = _context.Dispositivos
            .Join(
                _context.TipoDispositivos, //join TiposDispositivos
                d => d.IdTipoDispositivo, //ON dispositivo.IdTipoDispositivo
                td => td.IdTipoDispositivo, // = tipoDispositivo.IdTipoDispositivo
                (dispositivo, tipoDispositivo) => new { dispositivo, tipoDispositivo.Nome }
            )
            .GroupBy(item => item.Nome)//agrupa dispositivos por nome do tipo
            .Select(grupo => new ItemAgrupado//cria a lista de item agrupado para retornar somente nome e quantidade
            {
                Nome = grupo.Key,
                Quantidade = grupo.Count()
            })
            .ToList();

            //lista de locais
            var locais = _context.LocalDispositivos
            .OrderBy(local => local.Nome) //ordena locais por nome
            .ToList();//buscar os locais cadastrados, ordenar pelo nome e converter para lista

            //VIEW MODEL
            //Cria a ViewModel com todas as informaçoes que a pagina precisa
            DashboardViewModel viewModel = new DashboardViewModel
            {
                //usuario?.NomeUsuario -> Se usuario não for null pegue o nomeUsuario(nome que está no banco)
                //?? "Usuario" -> se nao for null retorne usuario com nome por padrão

                NomeUsuario = usuario?.NomeUsuario ?? "Usuario",
                FotoUsuario = "~/assets/img/img-perfil.png",

                TotalDispositivos = _context.Dispositivos.Count(),
                TotalAtivos = _context.Dispositivos.Count(d => d.SituacaoOperacional == "Operando"),
                TotalEmManutencao = _context.Dispositivos.Count(d => d.SituacaoOperacional == "Em manutenção"),
                TotalInoperantes = _context.Dispositivos.Count(d => d.SituacaoOperacional == "Inoperante"),

                DispositivoPorTipo = dispositivosPorTipo,
                Locais = locais
            };
            return View(viewModel);

        }
    }
}