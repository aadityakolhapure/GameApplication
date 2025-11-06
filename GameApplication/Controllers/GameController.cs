using GameApplication.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace GameApplication.Controllers
{
    public class GameController : Controller
    {
        private readonly string baseUrl = "https://www.freetogame.com/api";

        public async Task<ActionResult> Index(
            string platform = "pc",
            string category = "",
            string sortBy = "",
            string search = "",
            int page = 1)
        {
            int pageSize = 12; 

            string url = $"{baseUrl}/games?platform={platform}";
            if (!string.IsNullOrEmpty(category)) url += $"&category={category}";
            if (!string.IsNullOrEmpty(sortBy)) url += $"&sort-by={sortBy}";

            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetStringAsync(url);
                var games = JsonConvert.DeserializeObject<List<Game>>(response);

                // 🔍 Search Filter
                if (!string.IsNullOrEmpty(search))
                {
                    games = games
                        .Where(g => g.title.ToLower().Contains(search.ToLower()))
                        .ToList();
                }

                // 🧮 Pagination Logic
                int totalGames = games.Count;
                var pagedGames = games
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = (int)Math.Ceiling(totalGames / (double)pageSize);
                ViewBag.Platform = platform;
                ViewBag.Category = category;
                ViewBag.SortBy = sortBy;
                ViewBag.Search = search;

                return View(pagedGames);
            }
        }

        public async Task<ActionResult> Details(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetStringAsync($"{baseUrl}/game?id={id}");
                var game = JsonConvert.DeserializeObject<Game>(response);
                return View(game);
            }
        }
    }
}
