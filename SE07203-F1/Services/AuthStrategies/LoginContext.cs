using Microsoft.AspNetCore.Mvc;
using SE07203_F1.Models;
using SE07203_F1.Data;

namespace SE07203_F1.Services.AuthStrategies
{
    // Context: Chứa Strategy và thực hiện logic chung
    public class LoginContext
    {
        private readonly IAuthStrategy _strategy;

        public LoginContext(IAuthStrategy strategy)
        {
            _strategy = strategy;
        }

        public IActionResult Login(Account account, Controller controller, ApplicationDbContext context)
        {
            // 1. Logic Luu Session CHUNG (Thực hiện tại Context)
            controller.HttpContext.Session.SetString("username", account.Username);
            controller.HttpContext.Session.SetString("fullname", account.Fullname);
            controller.HttpContext.Session.SetInt32("id", account.Id);
            controller.HttpContext.Session.SetString("AccountId", account.Id.ToString());
            controller.HttpContext.Session.SetString("role", account.Role?.Name ?? "Student");

            // 2. Chay Logic rieng biet (ExecuteLogin) dua tren Strategy da chon
            return _strategy.ExecuteLogin(account, controller, context);
        }
    }
}