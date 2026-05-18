using LessonsSheet.Entities.Dictionaries;
using LessonsSheet.Entities.Main;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LessonsSheet.Entities
{
    [Table("Cabinets")]
    public class Cabinet : ChangableData
    {
        [Required]
        public string ShortName { get; set; }

        public string FullName { get; set; }


        public List<LessonData> LessonData { get; set; } // navigation property
    }
}
