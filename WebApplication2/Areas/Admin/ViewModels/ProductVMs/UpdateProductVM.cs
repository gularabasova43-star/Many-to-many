using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using WebApplication2.Models;

namespace WebApplication2.Areas.Admin.ViewModels.ProductVMs
{
    public class UpdateProductVM
    {
        public int? Id { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public IEnumerable<int> TagIds { get; set; }

        public IEnumerable<ProductTag> Tags { get; set; }

        //public IEnumerable<ProductTag> ProductTags { get; set; } = 
        public string? MainPhoto { get; set; }
        public IEnumerable<string>? AdditionalPhotos { get; set; }
        public IFormFile? MainImage { get; set; }
        public IEnumerable<IFormFile>? AdditionalImages { get; set; }

    }
}
