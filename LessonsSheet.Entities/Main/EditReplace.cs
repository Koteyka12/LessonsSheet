using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LessonsSheet.Entities.Main
{
    public class EditReplace : BaseEntity
    {
        public int ReplaceGroup { get; set; }

        [Required]
        public Guid EditLessonId { get; set; }       // foreign key
        public EditLesson EditLesson { get; set; }          // navigation property

        [Required]
        public Guid LessonDataId { get; set; }          // foreign key
        public LessonData LessonData { get; set; }      // navigation property

        public List<EditCloven> EditClovens { get; set; }           // navigation property
    }
}
