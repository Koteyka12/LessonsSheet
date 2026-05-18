using System.ComponentModel.DataAnnotations;

namespace LessonsSheet.Entities.Site
{
    public class Group : BaseEntity
    {
        [Required]
        public string ShortName { get; set; }
    }
}
