using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using D_DWeb.Data;
using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Serilog;
using Microsoft.AspNetCore.Authorization;

namespace D_DWeb.Controllers
{
    /*
     * This controller handles for admin/editor to search for monsters in the database and also 
     * provide CRUD operations via the BaseController
     */
    [Authorize(Roles = "Admin,Editor")]
    public class MonstersController : BaseController<Monster>
    {
        private readonly IMonsterRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public MonstersController(IUnitOfWork unitOfWork) : base(unitOfWork.GetRepository<IBaseRepository<Monster>>())
        {
            _unitOfWork = unitOfWork;
            _repository = (IMonsterRepository)_unitOfWork.GetRepository<IBaseRepository<Monster>>();
        }

        //This gets the search term and return all matching monsters
        // GET: Monsters/Search?searchTerm=dragon
        public virtual async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return View("SearchResults");
            }
            try
            {
                var entities = await _repository.GetAsync(
                    e => EF.Functions.Like(EF.Property<string>(e, "Name"), $"%{searchTerm}%")
                );
                Log.Information($"Searched for  with term: {searchTerm}");
                ViewBag.SearchTerm = searchTerm;
                return View("SearchResults", entities);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error searching with term: {searchTerm}");
                return View("Error");
            }
        }
    }
}