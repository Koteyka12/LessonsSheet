using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LessonsSheet.Entities.Main
{
    public class EditCloven : BaseEntity
    {
        [Required]
        public Guid EditLessonId { get; set; }          // foreign key
        public EditLesson EditLesson { get; set; }      // navigation property

        [Required]
        public Guid LessonDataId { get; set; }          // foreign key
        public LessonData LessonData { get; set; }      // navigation property
    }
}
