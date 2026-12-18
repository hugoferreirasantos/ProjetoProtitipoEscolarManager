using EM.Domain.Enumeradores;
using System.ComponentModel.DataAnnotations;

namespace EM.Web.Models
{
    public class AlunoViewModel
    {
        [Required]
        [Range(1, 999999999)]
        public int Matricula { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public EnumeradorSexo? Sexo { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime? Nascimento { get; set; }

        public string? CPF { get; set; }
    }
}
