using LessonsSheet.Common.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LessonsSheet.Entities
{
    [Table("Groups")]
    public class Group : BaseEntity
    {
        [Required]
        public string ShortName { get; set; }

        public GroupCourses Course { get; set; }

        public string Specialization { get; set; }


        public List<EditLesson> EditLessons { get; set; }           // navigation property
    }
}
