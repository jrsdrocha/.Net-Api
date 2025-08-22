namespace dotnetApi.Dominio.DTOs

{
    public class LoginDTO
    {
        public LoginDTO(string email)
        {
            this.Email = email;

        }
        public string Email { get; set; } = default!;
        public string Senha { get; set; } = default!;
    }
}