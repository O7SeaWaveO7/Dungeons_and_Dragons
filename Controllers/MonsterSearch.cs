using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using D_DWeb.Data;
using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Serilog;
using Microsoft.AspNetCore.Authorization;


/*
 * This is a sperate controller for users to search for a monster 
 * for a better controller organization
 */
namespace D_DWeb.Controllers
{
    [AllowAnonymous]
    public class MonsterSearchController : BaseController<Monster>
    {
        private readonly IMonsterRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpClientFactory _httpClientFactory;

        public MonsterSearchController(IUnitOfWork unitOfWork, IHttpClientFactory httpClientFactory) : base(unitOfWork.GetRepository<IBaseRepository<Monster>>())
        {
            _unitOfWork = unitOfWork;
            _repository = (IMonsterRepository)_unitOfWork.GetRepository<IBaseRepository<Monster>>();
            _httpClientFactory = httpClientFactory;
        }

        //GET: MonsterSearch
        //public IActionResult Index()
        //{
        //    return View();
        //}

        //This gets the search term and return all matching monsters
        // GET: MonsterSearch/Search?searchTerm=dragon
        [AllowAnonymous]
        public async Task<IActionResult> Search(string searchTerm, int? pageNumber, string sortOrder)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return View("Index");
            }

            if (string.IsNullOrWhiteSpace(sortOrder))
            {
                sortOrder = "asc"; //default to ascending
            }

            ViewBag.CurrentOrder = sortOrder;
            ViewBag.NextOrder = sortOrder == "asc" ? "desc" : "asc";

            bool ascending = sortOrder == "asc";

            int pageSize = 12;

            // Search for monsters matching the search term, and paginate.
            //var monsters = await _repository.GetPaginatedAsync(
            //    pageNumber ?? 1,
            //    pageSize,
            //    m => EF.Functions.Like(m.Name, $"%{searchTerm}%")
            //);

            Func<IQueryable<Monster>, IOrderedQueryable<Monster>> orderBy = null;

            if (sortOrder == "asc")
            {
                orderBy = query => query.OrderBy(m => m.Name);
            }
            else 
            {
                orderBy = query => query.OrderByDescending(m => m.Name);
            }

            var paginatedAndSortedMonsters = await _repository.GetSortedAndPaginatedAsync(
                pageNumber: pageNumber ?? 1,
                pageSize,
                filter: m => EF.Functions.Like(m.Name, $"%{searchTerm}%"),
                orderBy: orderBy
            );

            Log.Information($"User searched for monsters with term: {searchTerm}");
            ViewBag.SearchTerm = searchTerm;
            return View("SearchResults", paginatedAndSortedMonsters);
        }

        // This gets the detailed info for a specific monster from the D&D 5e API
        // GET: MonsterSearch/Details?index=adult-blue-dragon
        [AllowAnonymous]
        public async Task<IActionResult> DetailsByIndex(string index)
        {
            if (string.IsNullOrWhiteSpace(index))
            {
                return NotFound();
            }

            try
            {
                // Get basic monster info from database
                var monsters = await _repository.GetAsync(m => m.Index == index);
                var monster = monsters.FirstOrDefault();

                if (monster == null)
                {
                    return NotFound();
                }

                // Fetch detailed monster data from the API
                var httpClient = _httpClientFactory.CreateClient();
                var apiUrl = $"https://www.dnd5eapi.co{monster.Url}";

                Log.Information($"Fetching monster details from API: {apiUrl}");

                var response = await httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var monsterDetails = JsonSerializer.Deserialize<MonsterDetailViewModel>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    Log.Information($"User viewed details for monster: {monster.Name}");
                    return View(monsterDetails);
                }
                else
                {
                    Log.Warning($"Failed to fetch monster details from API. Status: {response.StatusCode}");
                    // Return basic info if API fails
                    ViewBag.ErrorMessage = "Could not load detailed monster information from API.";
                    return View("BasicDetails", monster);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error fetching monster details");
                return View("Error");
            }
        }
    }
}