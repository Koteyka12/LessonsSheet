using LessonsSheet.Entities.Dictionaries;
using LessonsSheet.Entities.Main;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LessonsSheet.Entities
{
    [Table("Teachers")]
    public class Teacher : ChangableData
    {
        [Required]
        public string FullName { get; set; }


        public List<LessonData> LessonData { get; set; }    // navigation property
    }
}
