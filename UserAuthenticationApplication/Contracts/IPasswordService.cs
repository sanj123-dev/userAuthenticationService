namespace UserAuthenticationApplication.Contracts;

public interface IPasswordService
{
    public string HashedPassword(string password);
    public bool VerifyPassword(string hasedPassword, string providedPassword);
}
