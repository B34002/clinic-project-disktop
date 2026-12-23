using clincc.Models;

namespace clincc.Controllers
{
    /// <summary>
    /// Controller: إدارة عمليات تسجيل الدخول والتحقق من الهوية عبر UserModel
    /// </summary>
    public class AuthController
    {
        public bool Login(string username, string password)
        {
            return UserModel.ValidateCredentials(username, password);
        }
    }
}
