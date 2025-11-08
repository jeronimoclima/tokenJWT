using System.ComponentModel.DataAnnotations;

namespace token.Dto
{
    public class LoginDTo
    {
        [Required(ErrorMessage = "O Campo Email é obrigatorio!"), EmailAddress(ErrorMessage = "Email invalido!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O Campo senha é obrigatorio!")]
        public string Senha { get; set; }
    }
}
