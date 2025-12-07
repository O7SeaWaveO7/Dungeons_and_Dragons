using D_DWeb.Data;
using D_DWeb.Data.Entities;
using D_DWeb.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace D_DWeb.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ClassController : BaseController<Classes>
    {
        private readonly IClassesRepository _repository;
        private IUnitOfWork _unitOfWork;
        public ClassController(IUnitOfWork unitOfWork) : base(unitOfWork.GetRepository<IBaseRepository<Classes>>())
        {
            _unitOfWork = unitOfWork;
            _repository = (IClassesRepository)_unitOfWork.GetRepository<IBaseRepository<Classes>>();
        }
    }
}
