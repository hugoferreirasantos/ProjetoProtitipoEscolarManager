
using EM.Domain.Entidades;
using EM.Domain.Enumeradores;
using EM.Repository.Repositorios;
using EM.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace EM.Web.Controllers;

public class AlunoController : Controller
{
    private readonly RepositorioAluno _repositorio;
    private readonly ILogger<AlunoController> _logger;

    public AlunoController(
        RepositorioAluno repositorio,
        ILogger<AlunoController> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    // LISTAR E PESQUISAR ALUNOS
    [HttpGet]
    public IActionResult Index(string? opcao, string? filtro)
    {
        try
        {
            IEnumerable<Aluno> alunos;

            if (string.IsNullOrWhiteSpace(filtro))
            {
                alunos = _repositorio.GetAll();
            }
            else if (opcao == "Matricula")
            {
                if (!int.TryParse(filtro, out int matricula))
                {
                    ModelState.AddModelError(
                        "filtro",
                        "Informe uma matrícula válida.");

                    alunos = Enumerable.Empty<Aluno>();
                }
                else
                {
                    var aluno = _repositorio.GetByMatricula(matricula);

                    alunos = aluno == null
                        ? Enumerable.Empty<Aluno>()
                        : new List<Aluno> { aluno };
                }
            }
            else
            {
                alunos = _repositorio.GetByContendoNoNome(filtro);
            }

            ViewBag.Opcao = opcao ?? "Nome";
            ViewBag.Filtro = filtro;

            return View(alunos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar alunos.");

            TempData["Erro"] =
                "Não foi possível consultar os alunos.";

            return View(Enumerable.Empty<Aluno>());
        }
    }

    // ABRIR TELA DE CADASTRO
    [HttpGet]
    public IActionResult Criar()
    {
        var aluno = new AlunoViewModel()
        {
            Matricula = _repositorio.ObterProximaMatricula()
        };

        return View(aluno);
    }

    // SALVAR ALUNO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Criar(AlunoViewModel model)
    {
        ValidarModelo(model);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var existente =
                _repositorio.GetByMatricula(model.Matricula);

            if (existente != null)
            {
                ModelState.AddModelError(
                    "Matricula",
                    "Esta matrícula já está cadastrada.");

                return View(model);
            }

            var aluno = new Aluno
            {
                Matricula = model.Matricula,
                Nome = model.Nome.Trim(),
                CPF = NormalizarCpf(model.CPF),
                Nascimento = model.Nascimento!.Value,
                Sexo = model.Sexo!.Value
            };

            _repositorio.Add(aluno);

            TempData["Sucesso"] =
                "Aluno cadastrado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao cadastrar aluno.");

            ModelState.AddModelError(
                "",
                "Erro ao cadastrar aluno. Verifique os dados.");

            return View(model);
        }
    }

    // ABRIR TELA DE EDIÇÃO
    [HttpGet]
    public IActionResult Editar(int matricula)
    {
        try
        {
            var aluno =
                _repositorio.GetByMatricula(matricula);

            if (aluno == null)
            {
                TempData["Erro"] = "Aluno não encontrado.";

                return RedirectToAction(nameof(Index));
            }

            var model = new AlunoViewModel
            {
                Matricula = aluno.Matricula,
                Nome = aluno.Nome,
                CPF = aluno.CPF,
                Nascimento = aluno.Nascimento,
                Sexo = aluno.Sexo
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar aluno.");

            TempData["Erro"] =
                "Não foi possível carregar o aluno.";

            return RedirectToAction(nameof(Index));
        }
    }

    // ATUALIZAR ALUNO
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(
        int matricula,
        AlunoViewModel model)
    {
        // Utiliza a matrícula da rota como identificador.
        model.Matricula = matricula;

        ValidarModelo(model);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var aluno =
                _repositorio.GetByMatricula(matricula);

            if (aluno == null)
            {
                TempData["Erro"] = "Aluno não encontrado.";

                return RedirectToAction(nameof(Index));
            }

            aluno.Nome = model.Nome.Trim();
            aluno.CPF = NormalizarCpf(model.CPF);
            aluno.Nascimento = model.Nascimento!.Value;
            aluno.Sexo = model.Sexo!.Value;

            _repositorio.Update(aluno);

            TempData["Sucesso"] =
                "Aluno atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar aluno.");

            ModelState.AddModelError(
                "",
                "Não foi possível atualizar o aluno.");

            return View(model);
        }
    }

    // ABRIR TELA DE EXCLUSÃO
    [HttpGet]
    public IActionResult Excluir(int matricula)
    {
        try
        {
            var aluno =
                _repositorio.GetByMatricula(matricula);

            if (aluno == null)
            {
                TempData["Erro"] = "Aluno não encontrado.";

                return RedirectToAction(nameof(Index));
            }

            return View(aluno);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao consultar aluno.");

            TempData["Erro"] =
                "Não foi possível carregar o aluno.";

            return RedirectToAction(nameof(Index));
        }
    }

    // CONFIRMAR EXCLUSÃO
    [HttpPost]
    [ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmarExclusao(int matricula)
    {
        try
        {
            var aluno =
                _repositorio.GetByMatricula(matricula);

            if (aluno == null)
            {
                TempData["Erro"] = "Aluno não encontrado.";

                return RedirectToAction(nameof(Index));
            }

            _repositorio.Remove(aluno);

            TempData["Sucesso"] =
                "Aluno excluído com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao excluir aluno.");

            TempData["Erro"] =
                "Não foi possível excluir o aluno.";

            return RedirectToAction(nameof(Index));
        }
    }

    // VALIDAÇÕES
    private void ValidarModelo(AlunoViewModel model)
    {
        if (model.Nascimento.HasValue &&
            model.Nascimento.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(
                "Nascimento",
                "A data de nascimento não pode ser futura.");
        }

        if (model.Sexo.HasValue &&
            !Enum.IsDefined(typeof(EnumeradorSexo), model.Sexo.Value))
        {
            ModelState.AddModelError(
                "Sexo",
                "Selecione um sexo válido.");
        }

        if (!string.IsNullOrWhiteSpace(model.CPF) &&
            !CpfValido(model.CPF))
        {
            ModelState.AddModelError(
                "CPF",
                "Informe um CPF válido.");
        }
    }

    // REMOVER MÁSCARA DO CPF
    private static string? NormalizarCpf(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return null;

        return Regex.Replace(cpf, @"\D", "");
    }

    // VALIDAR CPF
    private static bool CpfValido(string cpf)
    {
        cpf = NormalizarCpf(cpf)!;

        if (cpf.Length != 11)
            return false;

        if (cpf.Distinct().Count() == 1)
            return false;

        int soma = 0;

        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);

        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;

        soma = 0;

        for (int i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * (11 - i);

        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;

        return digito1 == cpf[9] - '0' &&
               digito2 == cpf[10] - '0';
    }
}
