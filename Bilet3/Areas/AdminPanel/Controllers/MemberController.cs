using Bilet3.Areas.AdminPanel.ViewModels;
using Bilet3.DAL;
using Bilet3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet3.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class MemberController : Controller
    {

        private ScenicDbContext _context { get; }

        public MemberController(ScenicDbContext context)
        {
            _context = context;
            
        }
        public IActionResult Index()
        {

            List<Member>members=_context.members.Where(t=>!t.isDeleted).ToList();
            return View(members);
        }


        public async Task<IActionResult>Delete(int? id)
        {
            if (id == null) return BadRequest();
            Member existMember=_context.members.Where(t=>!t.isDeleted).FirstOrDefault(c=>c.Id==id);
            if(existMember == null) return NotFound();
            existMember.isDeleted= true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(CreateVM createVM)
        {
            
           
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("input","write correct info");
            }
            if (createVM == null) return NotFound();
            Member vm = new Member
            {
                ImageUrl=createVM.ImageUrl,
                Name=createVM.Name,
                Position=createVM.Position,
            };

            _context.members.AddAsync(vm);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }


        public IActionResult Update(int?id)
        {
            if(id== null) return BadRequest();

            Member existMember=_context.members.Where(t=>!t.isDeleted).FirstOrDefault(c=>c.Id == id);
            if(existMember == null) return NotFound();

            UpdateVM vm = new UpdateVM
            {
                ImageUrl = existMember.ImageUrl,
                Name = existMember.Name,
                Position = existMember.Position,
            };
            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Update(int?id,UpdateVM updateVM)
        {
            if (id== null) return BadRequest();
            Member existMember = _context.members.Where(t => !t.isDeleted).FirstOrDefault(c => c.Id == id);
            if (existMember == null) return NotFound();

        
            existMember.ImageUrl = updateVM.ImageUrl;
                existMember.Name = updateVM.Name;
            existMember.Position = updateVM.Position;


             
            await _context.SaveChangesAsync(); 
            return RedirectToAction("Index");
              
            




        }



        
    }
}
