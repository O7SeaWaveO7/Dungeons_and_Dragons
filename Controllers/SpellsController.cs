using D_DWeb.Data;
using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace D_DWeb.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SpellsController : BaseController<Spells>
    {
        private readonly ISpellsRepository _repository;
        private IUnitOfWork _unitOfWork;
        public SpellsController(IUnitOfWork unitOfWork) : base(unitOfWork.GetRepository<IBaseRepository<Spells>>())
        {
            _unitOfWork = unitOfWork;
            _repository = (ISpellsRepository)_unitOfWork.GetRepository<IBaseRepository<Spells>>();
        }

        // GET /spells/all
        //[HttpGet("all")]
        public async Task<IActionResult> GetAllSpells()
        {
            var spells = await _repository.GetAllSpells();
            return View(spells);
        }

    }
}
