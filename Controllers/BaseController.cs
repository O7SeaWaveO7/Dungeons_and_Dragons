using D_DWeb.Data;
using D_DWeb.Data.Entities;
using Serilog;
using D_DWeb.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace D_DWeb.Controllers
{
    [Authorize]
    public class BaseController<T> : Controller where T : class
    {
        protected readonly IBaseRepository<T> _repository;

        public BaseController(IBaseRepository<T> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }


        [AllowAnonymous]
        //GET: Controller/Index - Returns all entity entries
        public virtual async Task<IActionResult> Index()
        {
            try
            {
                var entities = await _repository.GetAsync();
                Log.Information($"Displaying all {typeof(T).Name} entities");
                return View(entities);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving {typeof(T).Name} entities");
                return View("Error");
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: Controller/Create
        public virtual IActionResult Create()
        {
            return View();
        }

        // POST: Controller/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public virtual async Task<IActionResult> Create(T entity)
        {
            if (entity == null)
            {
                return BadRequest("Entity cannot be null");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repository.InsertAsync(entity);
                    await _repository.SaveAllAsync();
                    Log.Information($"Created new {typeof(T).Name}: {GetEntityName(entity)}");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Error creating {typeof(T).Name}");
                    ModelState.AddModelError("", "An error occurred while saving.");
                }
            }
            return View(entity);
        }


        // GET: Controller/Details/5
        [Authorize(Roles = "Admin,Editor")]
        public virtual async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var entity = await _repository.GetByIDAsync(id);
                if (entity == null)
                {
                    return NotFound();
                }

                Log.Information($"Viewing details for {typeof(T).Name}: {GetEntityName(entity)}");
                return View(entity);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving {typeof(T).Name} with ID {id}");
                return View("Error");
            }
        }


        // GET: Controller/Edit/5
        [Authorize(Roles = "Admin,Editor")]
        public virtual async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var entity = await _repository.GetByIDAsync(id);
                if (entity == null)
                {
                    return NotFound();
                }
                return View(entity);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving {typeof(T).Name} for edit with ID {id}");
                return View("Error");
            }
        }

        // POST: Controller/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Editor")]
        public virtual async Task<IActionResult> Edit(int id, T entity)
        {
            if (entity == null)
            {
                return BadRequest("Entity cannot be null");
            }

            if (id != GetEntityId(entity))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repository.UpdateAsync(entity);
                    await _repository.SaveAllAsync();
                    Log.Information($"Updated {typeof(T).Name}: {GetEntityName(entity)}");
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    var existId = await _repository.GetByIDAsync(id);
                    if (existId == null)
                    {
                        return NotFound();
                    }
                    throw;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"Error updating {typeof(T).Name} with ID {id}");
                    ModelState.AddModelError("", "An error occurred while updating.");
                }
            }
            return View(entity);
        }

        // GET: Controller/Delete/5
        [Authorize(Roles = "Admin")]
        public virtual async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var entity = await _repository.GetByIDAsync(id);
                if (entity == null)
                {
                    return NotFound();
                }
                return View(entity);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving {typeof(T).Name} for deletion with ID {id}");
                return View("Error");
            }
        }

        // POST: Controller/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public virtual async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var entity = await _repository.GetByIDAsync(id);
                if (entity != null)
                {
                    _repository.Delete(entity);
                    await _repository.SaveAllAsync();
                    Log.Information($"Deleted {typeof(T).Name}: {GetEntityName(entity)}");
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error deleting {typeof(T).Name} with ID {id}");
                TempData["ErrorMessage"] = "An error occurred while deleting.";
                return RedirectToAction(nameof(Index));
            }
        }


        // Thsee methods are used to help with generic enetity handling
        protected virtual int GetEntityId(T entity)
        {
            if (entity == null) return 0;

            try
            {
                // here its using type of T that is the entity type with get property by name 
                var idProperty = typeof(T).GetProperty("Id");
                if (idProperty != null)
                {
                    var value = idProperty.GetValue(entity);
                    if (value != null)
                    {
                        return Convert.ToInt32(value);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, $"Could not get ID from {typeof(T).Name}");
            }

            return 0;
        }

        protected virtual string GetEntityName(T entity)
        {
            if (entity == null) return "Unknown";

            try
            {
                // here its using type of T that is the entity type with get property name 
                var nameProperty = typeof(T).GetProperty("Name");
                if (nameProperty != null)
                {
                    var value = nameProperty.GetValue(entity);
                    if (value != null)
                    {
                        return value.ToString() ?? "Unknown";
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, $"Could not get Name from {typeof(T).Name}");
            }

            return typeof(T).Name;
        }
    }
}