using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WebApplication2.Areas.Admin.ViewModels.ProductVMs;
using WebApplication2.Data;
using WebApplication2.Helpers;
using WebApplication2.Models;

namespace WebApplication2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task <IActionResult> Index(int page=1 ,int take=5)
        {
           var productIds = await _context.ProductTags
                .Where(p => !p.IsDeleted)
                .Select(p => p.ProductId)
                .Distinct()
                .OrderByDescending(id => id)
                .Skip((page*take)-take)
                .Take(take)
               .ToListAsync();

            var products = await _context.Products
               
                .Where(p => productIds.Contains(p.Id) && !p.IsDeleted)
                 .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Include(p => p.ProductTags)
                .ThenInclude(p => p.Tag) 
                .OrderByDescending(p => p.Id)
                .ToListAsync();

         

           var getAllProductVMs = products
                .Select(p => new GetAllProductVM
            {
                Id = p.Id,
                MainImage = p.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image,
               Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category?.Name,
                Tags = p.ProductTags.Select(pt => pt.Tag.Name).ToList()
               
            })
                .ToList();

            int pageCount = await GetPageCount(take);
            Paginate<GetAllProductVM> paginate = new(getAllProductVMs, page, pageCount);
           return View(paginate);
        }


        public async Task<int> GetPageCount(int take)
        {
            int count = await _context.Products.Where(p => !p.IsDeleted).CountAsync();
            return (int)Math.Ceiling((decimal)count / take);
        }


        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (product == null) return NotFound();

            DetailProductVM vm = new()
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CategoryName = product.Category.Name,
                Images = product.ProductImages.Select(pi => pi.Image).ToList()
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (product == null) return NotFound();

            product.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Create()
          {
            ViewBag.categories = await GetAllCategories();
            ViewBag.Tags = await GetAllTags();
            return View();
          }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.categories = await GetAllCategories();
                ViewBag.Tags = await GetAllTags();
                return View();
            }


          if(!request.MainImage.CheckFileType("image/"))
            {
                ModelState.AddModelError("MainImage", "Sekil tipi olmalidir");
                ViewBag.categories = await GetAllCategories();
                ViewBag.Tags = await GetAllTags();
                return View();
            }

            if (request.MainImage.CheckFileSize(2000))
            {
                ModelState.AddModelError("MainImage", "Sekil olcusu max 2MB olmalidir");
                ViewBag.categories = await GetAllCategories();
                ViewBag.Tags = await GetAllTags();
                return View();
            }

             foreach (var item in request.AdditionalImages)
            {
                if (!item.CheckFileType("image/"))
                {
                    ModelState.AddModelError("AdditionalImages", "Sekil tipi olmalidir");
                    ViewBag.categories = await GetAllCategories();
                    ViewBag.Tags = await GetAllTags();
                    return View();
                }

                if (item.CheckFileSize(2000))
                {
                    ModelState.AddModelError("AdditionalImages", "Sekil olcusu max 2MB olmalidir");
                    ViewBag.categories = await GetAllCategories();
                    ViewBag.Tags = await GetAllTags();
                    return View();
                }
            }

             bool isExist = await _context.Categories.AnyAsync(m => m.Id == request.CategoryId && !m.IsDeleted);

             if (!isExist)
             {
                 ViewBag.Categories = await GetAllCategories();
                ViewBag.Tags = await GetAllTags();
                ModelState.AddModelError("CategoryId", "Category tapilmadi");
                return View();
             }

             List<ProductImage> productImages = new();

            string mainFileName = request.MainImage.GenerateFileName();
            string mainImagePath = _env.WebRootPath.GetFilePath("img",mainFileName);
            request.MainImage.SaveFile(mainImagePath);

            ProductImage newMainImage = new()
            {
                Image = mainFileName,
                IsMain = true
            };
            productImages.Add(newMainImage);
            foreach(var item in request.AdditionalImages)
            {
                string additionalFileName = item.GenerateFileName();
               string  additionalImagePath = _env.WebRootPath.GetFilePath("img", additionalFileName);
                item.SaveFile(additionalImagePath);

                ProductImage newAdditionalImage = new()
                {
                    Image = additionalFileName,
                   
                };
              productImages.Add(newAdditionalImage);
            }


            Product newProduct = new()
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                ProductImages = productImages
            };
            await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();
            foreach (var tagId in request.TagIds)
            {
                ProductTag productTag = new()
                {
                    ProductId = newProduct.Id,
                    TagId = tagId
                };
                await _context.ProductTags.AddAsync(productTag);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult>Update(int? id)
        {
            if (id == null) return BadRequest();

            var productId = await _context.ProductTags
               .Where(p => !p.IsDeleted && p.ProductId == id)
               .Select(p => p.ProductId)
               .Distinct()             
              .FirstOrDefaultAsync();

            var product = await _context.Products

                .Where(p => p.Id == productId && !p.IsDeleted)
                 .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Include(p => p.ProductTags)
                .ThenInclude(p => p.Tag)           
                .FirstOrDefaultAsync();

            if (product == null) return NotFound();

            var tagIds = product.ProductTags.Select(pt => pt.TagId).ToList();

            var tags = await _context.Tags
                .Where(t => !t.IsDeleted && !tagIds.Contains(t.Id))
                
                .ToListAsync();

            ViewBag.categories = await GetAllCategories();
            ViewBag.Tags = tags;

            UpdateProductVM updateProductVM = new()
            {
               Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId.Value,
                MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image,
                AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image),
                  Tags = product.ProductTags,  
                  //ProductTags = product.ProductTags 
            };
            return View(updateProductVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateProductVM request)
        {

            if (id == null) return BadRequest();

            Product? product = await _context.Products
               .Include(p => p.ProductImages)
               .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (product == null) return NotFound();

            bool isExist = await _context.Categories.AnyAsync(m => m.Id == request.CategoryId && !m.IsDeleted);

            if (!isExist)
            {
                ViewBag.Categories = await GetAllCategories();

                request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                request.AdditionalPhotos = product.ProductImages.Where(pi => !pi.IsMain).Select(pi => pi.Image).ToList();
                ModelState.AddModelError("CategoryId", "Category tapilmadi");
                return View(request);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.categories = await GetAllCategories();


                request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                request.AdditionalPhotos = product.ProductImages
                    .Where(pi => !pi.IsMain)
                    .Select(pi => pi.Image)
                    .ToList();
                return View(request);
            }

            if (request.MainImage != null)
            {
                if (!request.MainImage.CheckFileType("image/"))
                {
                    ModelState.AddModelError("MainImage", "Sekil tipi olmalidir");
                    request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                    request.AdditionalPhotos = product.ProductImages
                        .Where(pi => !pi.IsMain)
                        .Select(pi => pi.Image)
                        .ToList();
                    ViewBag.categories = await GetAllCategories();
                    return View(request);
                }

                if (request.MainImage.CheckFileSize(2000))
                {
                    ModelState.AddModelError("MainImage", "Sekil olcusu max 2MB olmalidir");
                    request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                    request.AdditionalPhotos = product.ProductImages
                        .Where(pi => !pi.IsMain)
                        .Select(pi => pi.Image)
                        .ToList();
                    ViewBag.categories = await GetAllCategories();
                    return View(request);
                }
            }
            if (request.AdditionalImages != null)
            {
                foreach (var item in request.AdditionalImages)
                {
                    if (!item.CheckFileType("image/"))
                    {
                        ModelState.AddModelError("AdditionalImages", "Sekil tipi olmalidir");
                        request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                        request.AdditionalPhotos = product.ProductImages
                            .Where(pi => !pi.IsMain)
                            .Select(pi => pi.Image)
                            .ToList();
                        ViewBag.categories = await GetAllCategories();
                        return View(request);
                    }

                    if (item.CheckFileSize(2000))
                    {
                        ModelState.AddModelError("AdditionalImages", "Sekil olcusu max 2MB olmalidir");
                        request.MainPhoto = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image;
                        request.AdditionalPhotos = product.ProductImages
                            .Where(pi => !pi.IsMain)
                            .Select(pi => pi.Image)
                            .ToList();
                        ViewBag.categories = await GetAllCategories();
                        return View(request);
                    }

                }


            }
            if (request.MainImage != null)
            {
                string oldMainPath = _env.WebRootPath.GetFilePath("img", product.ProductImages
                    .FirstOrDefault(pi => pi.IsMain)?.Image);
                oldMainPath.DeleteFile();
                string mainFileName = request.MainImage.GenerateFileName();
                string mainPath = _env.WebRootPath.GetFilePath("img", mainFileName);
                request.MainImage.SaveFile(mainPath);
                product.ProductImages.FirstOrDefault(pi => pi.IsMain).Image = mainFileName;
            }

            if (request.AdditionalImages != null)
            {
                var oldAdditionalImages = product.ProductImages
                    .Where(pi => !pi.IsMain)
                    .ToList();

                foreach (var item in oldAdditionalImages)
                {
                    string oldAdditionalPath = _env.WebRootPath.GetFilePath("img", item.Image);
                    oldAdditionalPath.DeleteFile();
                }

                foreach (var item in request.AdditionalImages)
                {
                    string additionalFileName = item.GenerateFileName();
                    string additionalPath = _env.WebRootPath.GetFilePath("img", additionalFileName);
                    item.SaveFile(additionalPath);

                    product.ProductImages.FirstOrDefault(p => !p.IsMain)?.Image = additionalFileName;
                }
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

           
        public async Task<IActionResult> DeleteTag(int? id, int? productId)
        {
            if (id == null || productId == null) return BadRequest();

            ProductTag? productTag = await _context.ProductTags.FirstOrDefaultAsync(m => m.TagId == id && m.
            ProductId == productId && !m.IsDeleted);

            if (productTag == null) return NotFound();
            _context.ProductTags.Remove(productTag);
            await _context.SaveChangesAsync();

            Tag tag = await _context.Tags.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            return Ok(tag);
        }
        
          
        public async Task<SelectList> GetAllCategories()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();
            return new SelectList(categories, "Id", "Name");
        }
        public async Task<SelectList> GetAllTags()
        {
            var tags = await _context.Tags
                .Where(c => !c.IsDeleted)
                .ToListAsync();
            return new SelectList(tags, "Id", "Name");
        }
    }
}
