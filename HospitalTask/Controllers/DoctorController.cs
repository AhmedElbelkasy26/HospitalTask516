using HospitalTask.DataAccess;
using HospitalTask.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalTask.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index(int? spcId , string? name , int page =1)
        {
            var itemsInPage = 2;
            var specials = _dbContext.Specializations.ToList();

            var docs = _dbContext.Doctors.Include(e=>e.Specialization).AsQueryable();
            if (spcId != null && spcId !=0 )
            {
                docs=docs.Where(e=>e.SpecializationId ==  spcId);
            }

            if (name != null)
            {
                docs= docs.Where(e=>e.Name.Contains(name));
            }

            int pageNumber = (int)Math.Ceiling((double)docs.Count() / itemsInPage);
            docs = docs.Skip((page-1)*itemsInPage).Take(itemsInPage);

            var m = new IndexViewVM() { Doctors = docs.ToList(), Specializations = specials  , 
                spcId = spcId ?? 0  , Name=name??"",
                PageNumber= pageNumber , CurrentPage=page
            };
            return View(m);
        }
    }
}
