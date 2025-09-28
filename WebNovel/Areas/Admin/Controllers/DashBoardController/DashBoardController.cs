using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebNovel.Data;

namespace WebNovel.Areas.Admin.Controllers.DashBoardController
{

    // GET: Admin/DashBoard
    public class DashboardController : Controller
    {
        private DarkNovelDbContext db = new DarkNovelDbContext();

        public ActionResult Index()
        {
            // Đếm số lượng
            var totalNovels = db.Novels.Count();
            var totalUsers = db.Users.Count();
            var activeUsers = db.Users.Count(u => u.IsActive); // nếu có cột IsActive
            var totalChapters = db.Chapters.Count();

            // Tính doanh thu coin (nếu bạn lưu trong CoinTransactions)
            var coinRevenue = db.CoinTransactions.Sum(c => (decimal?)c.Amount) ?? 0;

            // Truyền dữ liệu sang View
            ViewBag.TotalNovels = totalNovels;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.ActiveUsers = activeUsers;
            ViewBag.TotalChapters = totalChapters;
            ViewBag.CoinRevenue = coinRevenue;

            return View();
        }
    }

}