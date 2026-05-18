using System.ComponentModel.DataAnnotations;

namespace LessonsSheet.Entities.Site
{
    public class Teacher : BaseEntity
    {
        [Required]
        public string FullName { get; set; }
    }
}
