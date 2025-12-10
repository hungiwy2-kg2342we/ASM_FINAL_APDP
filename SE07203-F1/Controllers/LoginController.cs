using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;
using SE07203_F1.Services.AuthStrategies; // <-- QUAN TRỌNG: Bổ sung namespace này

namespace SE07203_F1.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Roles = _context.Roles.ToList(); // load roles cho dropdown
            ViewBag.ErrorMessage = string.Empty;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, int roleId)
        {
            ViewBag.Roles = _context.Roles.ToList();

            // 1. Xác thực cơ bản: Tìm tài khoản
            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

            if (account == null)
            {
                ViewBag.ErrorMessage = "Username or password is incorrect!";
                return View("Index");
            }

            if (account.RoleId != roleId)
            {
                ViewBag.ErrorMessage = "Selected role does not match your account!";
                return View("Index");
            }

            // ===============================================
            // ⭐ SỬ DỤNG STRATEGY DESIGN PATTERN
            // ===============================================

            // 2. Xác định Strategy dựa trên Role
            IAuthStrategy strategy = null;

            switch (account.Role?.Name)
            {
                case "Admin":
                    strategy = new AdminLoginStrategy();
                    break;
                case "Lecturer":
                    strategy = new LecturerLoginStrategy();
                    break;
                case "Student":
                    strategy = new StudentLoginStrategy();
                    break;
                default:
                    // Mặc định hoặc xử lý vai trò không xác định
                    strategy = new AdminLoginStrategy();
                    break;
            }

            // 3. Sử dụng Context để thực thi Strategy
            var loginContext = new LoginContext(strategy);

            // Hàm Login của Context sẽ:
            // a) Lưu Session chung (username, id, role,...)
            // b) Gọi ExecuteLogin() của Strategy để kiểm tra Profile và chuyển hướng
            return loginContext.Login(account, this, _context);
        }
    }
}