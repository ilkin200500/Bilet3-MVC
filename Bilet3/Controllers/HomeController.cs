using Bilet3.DAL;
using Bilet3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet3.Controllers
{
    public class HomeController : Controller
    {

        private ScenicDbContext _context { get; }

        public HomeController(ScenicDbContext context)
        {
            _context = context;
            
        }
        public IActionResult Index()
        {
            List<Member> members = _context.members.ToList();
            return View(members);
        }
    }
}
