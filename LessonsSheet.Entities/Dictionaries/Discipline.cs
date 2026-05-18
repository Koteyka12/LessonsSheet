using LessonsSheet.Entities.Dictionaries;
using LessonsSheet.Entities.Main;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LessonsSheet.Entities
{
    [Table("Disciplines")]
    public class Discipline : ChangableData
    {
        [Required]
        public string Name { get; set; }


        public List<LessonData> LessonData { get; set; }    // navigation property
    }
}
