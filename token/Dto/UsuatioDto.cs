using System.ComponentModel.DataAnnotations;
using token.Enum;

namespace token.Dto
{
    public class UsuatioDto
    {
        [Required(ErrorMessage ="O Campo Email é obrigatorio!"), EmailAddress(ErrorMessage ="Email invalido!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O Campo usuario é obrigatorio!")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "O Campo senha é obrigatorio!")]
        public string Senha { get; set; }

        [Compare("Senha",ErrorMessage = "Senhas não coincidem!")]
        public string ComfirmarSenha { get; set; }

        [Required(ErrorMessage = "O Campo cargo é obrigatorio!")]
        public CargoEnum Cargo { get; set; }

    }
}
