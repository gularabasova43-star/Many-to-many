using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Areas.Admin.ViewModels.TagVMs
{
    public class UpdateTagVM
    {
        [Required]
        public string Name { get; set; }
    }
}
