using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Areas.Admin.ViewModels.TagVMs
{
    public class CreateTagVM
    {
        [Required]
        public string Name { get; set; }
    }
}
