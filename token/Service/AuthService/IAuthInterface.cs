using token.Dto;
using token.Model;

namespace token.Service.AuthService
{
    public interface IAuthInterface
    {
        Task<ResponseModel<UsuatioDto>> Registrar(UsuatioDto usuatioDto);
        Task<ResponseModel<string>> Login(LoginDTo loginDto);
    }
}
