using System.Reflection.Metadata.Ecma335;

namespace token.Model
{
    public class ResponseModel<T>
    {
        public T? Dados { get; set; }
        public string? Mensagem { get; set; } = string.Empty;
        public bool? Status { get; set; } = true;
    }
}
