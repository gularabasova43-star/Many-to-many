using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Areas.Admin.ViewModels.CategoryVMs;
using WebApplication2.Areas.Admin.ViewModels.TagVMs;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TagController : Controller
    {
        private readonly AppDbContext _context;

        public TagController(AppDbContext context)
        { 
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Tag> tags = await _context.Tags.OrderByDescending(m => m.Id)
                .Where(m => !m.IsDeleted).ToListAsync();

            IEnumerable<GetAllTagVM> getAllTagVMs = tags.Select(m =>
            new GetAllTagVM()
            {
                Id = m.Id,
                Name = m.Name

            });
            return View(getAllTagVMs);
        }

       
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(CreateTagVM request)
        {
            if (!ModelState.IsValid) return View();
            //var dbName= await _context.Categories.FirstOrDefaultAsync(m => m.Id==6);
            //string ctName = dbName.Name.ToLower().Trim();
            //string newName= category.Name.ToLower().Trim();
            bool isExist = await _context.Tags.AnyAsync(m => m.Name.ToLower().Trim() == request.Name.ToLower().Trim());
            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movcuddir");
                return View();
            }
            Tag newTag = new()
            {
                Name = request.Name,
            };

            await _context.Tags.AddAsync(newTag);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return BadRequest();
            Tag tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (tag == null) return NotFound();

            GetTagByIdVM getTagByIdVM = new()
            {
                Id = tag.Id,
                Name = tag.Name
            };
            return View(getTagByIdVM);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            Tag tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (tag == null) return NotFound();

            UpdateTagVM updateTagVM = new()
            {

                Name = tag.Name
            };

            return View(updateTagVM);
        }
        [HttpPost]

        public async Task<IActionResult> Update(int? id, UpdateTagVM request)
        {
            if (id == null) return BadRequest();
            if (!ModelState.IsValid) return View();
            Tag tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (tag == null) return NotFound();
            bool isExist = await _context.Tags.AnyAsync(m => m.Name.ToLower().Trim() == request.Name.ToLower().Trim() && m.Id != id);
            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movcuddir");
                return View();
            }
            tag.Name = request.Name;

       
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
           Tag tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (tag  == null) return NotFound();
   
            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
