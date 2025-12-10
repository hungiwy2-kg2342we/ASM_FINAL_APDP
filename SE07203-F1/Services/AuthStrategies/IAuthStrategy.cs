using SE07203_F1.Data;
using SE07203_F1.Models;
using Microsoft.AspNetCore.Mvc;

namespace SE07203_F1.Services.AuthStrategies
{
    // Interface Strategy: Dinh nghia phuong thuc thuc thi login
    public interface IAuthStrategy
    {
        // Nhận Account, Controller hiện tại (để thực hiện RedirectToAction), và DbContext (để truy cập DB nếu cần)
        IActionResult ExecuteLogin(Account account, Controller controller, ApplicationDbContext context);
    }
}