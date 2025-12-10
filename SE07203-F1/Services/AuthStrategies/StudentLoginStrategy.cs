using SE07203_F1.Models;
using Microsoft.AspNetCore.Mvc;
using SE07203_F1.Data;
using Microsoft.EntityFrameworkCore;

namespace SE07203_F1.Services.AuthStrategies
{
    public class StudentLoginStrategy : IAuthStrategy
    {
        public IActionResult ExecuteLogin(Account account, Controller controller, ApplicationDbContext context)
        {
            // Logic rieng: Kiem tra hồ sơ Sinh viên
            var studentProfile = context.Students.FirstOrDefault(s => s.AccountId == account.Id);

            if (studentProfile == null)
            {
                // Ép buộc hoàn thành hồ sơ Profile nếu chưa có
                controller.TempData["ErrorMessage"] = "Vui long hoan tat ho so sinh vien truoc khi su dung he thong.";
                return controller.RedirectToAction("Edit", "Profile");
            }

            // Chuyen huong den trang Lịch học
            return controller.RedirectToAction("Index", "Timetable");
        }
    }
}