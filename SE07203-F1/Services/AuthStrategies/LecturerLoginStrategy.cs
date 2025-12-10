using SE07203_F1.Models;
using Microsoft.AspNetCore.Mvc;
using SE07203_F1.Data;
using Microsoft.EntityFrameworkCore;

namespace SE07203_F1.Services.AuthStrategies
{
    public class LecturerLoginStrategy : IAuthStrategy
    {
        public IActionResult ExecuteLogin(Account account, Controller controller, ApplicationDbContext context)
        {
            // Logic rieng: Kiem tra hồ sơ Giảng viên
            var lecturerProfile = context.Lecturers.FirstOrDefault(l => l.AccountId == account.Id);

            if (lecturerProfile == null)
            {
                // Ép buộc hoàn thành hồ sơ Profile nếu chưa có
                controller.TempData["ErrorMessage"] = "Vui lòng hoan tat ho so giang vien truoc khi su dung he thong.";
                return controller.RedirectToAction("Edit", "Profile");
            }

            // Chuyen huong den trang Quan ly Diem danh
            return controller.RedirectToAction("Index", "Attendance");
        }
    }
}