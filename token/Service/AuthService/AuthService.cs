using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Diagnostics;
using token.Data;
using token.Dto;
using token.Model;
using token.SenhaService;

namespace token.Service.AuthService
{
    public class AuthService : IAuthInterface
    {
        private readonly BancoDados _context;
        private readonly ISenhaInterface _senhaInterface;

        public AuthService(BancoDados context , ISenhaInterface senhaInterface)
        {
            _context = context;
            _senhaInterface = senhaInterface;
        }

        public async Task<ResponseModel<UsuatioDto>> Registrar(UsuatioDto usuatioDto)
        {
            ResponseModel<UsuatioDto> resposta = new ResponseModel<UsuatioDto>();
            try
            {
             

                if (VerificaSeEmaileUsuarioJaExiste(usuatioDto))
                {
                    resposta.Mensagem = "Usuaario ja cadastrado no banco de dados!";
                       return resposta;

                }

                _senhaInterface.CriarSenhaHash(usuatioDto.Senha, out byte[] senhaHash, out byte[] senhaSalt);

                UsuarioModel usuario = new UsuarioModel()
                {
                    Usuario = usuatioDto.Usuario,
                    Email = usuatioDto.Email,
                    Cargo = usuatioDto.Cargo,
                    SenhaHash = senhaHash,
                    SenhaSalt = senhaSalt

                };

                _context.Add(usuario);
                await _context.SaveChangesAsync();

                resposta.Dados = usuatioDto;
                resposta.Mensagem = " Usuario cadastrado com sucesso!";
               
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
               
            }

            return resposta;
        }

        public async Task<ResponseModel<string>> Login(LoginDTo loginDto)
        {
            ResponseModel<string> resposta = new ResponseModel<string>();
            try
            {

                var user =await  _context.Usuario.FirstOrDefaultAsync(x=> x.Email == loginDto.Email);

                if (user == null)
                {
                    resposta.Mensagem = "Credencias invalidas!";
                    resposta.Status = false;
                    return resposta;
                }

                if (!_senhaInterface.VerificarSenhaHash(loginDto.Senha, user.SenhaHash, user.SenhaSalt))
                {
                    resposta.Mensagem = "Credencias invalidas!";
                    resposta.Status = false;
                    return resposta;
                }

                var token = _senhaInterface.CriarToken(user);

                resposta.Dados = token;
                resposta.Mensagem = "Usuario Logado com sucesso!";
                
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                return resposta;
            }

            return resposta;
        }


        public bool VerificaSeEmaileUsuarioJaExiste(UsuatioDto usuatioDto)
        {
            var user = _context.Usuario.FirstOrDefault(x => x.Usuario == usuatioDto.Usuario || x.Email == usuatioDto.Email);
            if (user == null) return false;


            return true;
        }
    }
}
