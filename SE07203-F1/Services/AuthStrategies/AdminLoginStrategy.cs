using SE07203_F1.Models;
using Microsoft.AspNetCore.Mvc;
using SE07203_F1.Data;

namespace SE07203_F1.Services.AuthStrategies
{
    public class AdminLoginStrategy : IAuthStrategy
    {
        public IActionResult ExecuteLogin(Account account, Controller controller, ApplicationDbContext context)
        {
            // Admin chỉ chuyển hướng về trang chủ
            return controller.RedirectToAction("Index", "Home");
        }
    }
}