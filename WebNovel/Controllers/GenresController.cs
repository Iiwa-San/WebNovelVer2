using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebNovel.Data;
using WebNovel.Models;

namespace WebNovel.Controllers
{
    public class GenresController : Controller
    {
        private readonly DarkNovelDbContext db = new DarkNovelDbContext();

        [HttpGet]
        public ActionResult UserGenres(string genres = "", int page = 1, int pageSize = 10)
        {
            var allGenres = db.Genres.ToList();
            ViewBag.AllGenres = allGenres;

            // Danh sách tag đã chọn
            var selectedGenres = string.IsNullOrEmpty(genres)
                ? new List<string>()
                : genres.Split(',').ToList();
            ViewBag.SelectedGenres = selectedGenres;

            var novels = db.Novels
                .Include("Author")
                .Include("NovelGenres.Genre")
                .ToList();

            // Tính số tag trùng
            var novelsWithMatch = novels
                .Select(n => new
                {
                    Novel = n,
                    MatchCount = n.NovelGenres.Count(ng => selectedGenres.Contains(ng.Genre.Name))
                })
                .OrderByDescending(x => x.MatchCount)  // nhiều tag trùng nhất lên đầu
                .ToList();

            // Phân trang
            var pagedNovels = novelsWithMatch
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => x.Novel)
                .ToList();

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling((double)novelsWithMatch.Count / pageSize);
            ViewBag.GenresQuery = string.Join(",", selectedGenres); // giữ query string

            return View(pagedNovels);
        }

        [HttpPost]
        public ActionResult SearchByGenres(List<string> genres)
        {
            if (genres == null || genres.Count == 0)
                return RedirectToAction("UserGenres");

            // chuyển sang GET, page = 1
            string genresQuery = string.Join(",", genres);
            return RedirectToAction("UserGenres", new { genres = genresQuery, page = 1 });
        }
    }
}