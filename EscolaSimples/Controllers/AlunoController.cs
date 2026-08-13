using EscolaSimples.Models;
using Microsoft.AspNetCore.Mvc;

namespace EscolaSimples.Controllers
{
    public class AlunoController : Controller
    {
        // GET: exibe o formulário em branco
        public IActionResult Criar()
        {
            return View();
        }

        // POST: recebe os dados já empacotados no Model via Model Binding
        [HttpPost]
        public IActionResult Criar(Aluno aluno)
        {
            return Content($"Aluno '{aluno.Nome}' com matrícula '{aluno.Matricula}' recebido com sucesso!");
        }
    }
}