using LessonsSheet.Common.Enums;
using LessonsSheet.Entities.Main;
using LessonsSheet.Entities.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LessonsSheet.Entities
{
    public class EditLesson : BaseEntity
    {
        public Guid SheetId { get; set; }
        public Sheet Sheet { get; set; }

        [Required]
        public WeekDays WeekDayIndex { get; set; }

        [Required]
        public int OrderNumber { get; set; }

        [Required]
        public Guid GroupId { get; set; }               // foreign key
        public Group Group { get; set; }                // navigation property

        [Required]
        public Guid LessonDataId { get; set; }          // foreign key
        public LessonData LessonData { get; set; }      // navigation property


        public List<EditReplace> EditReplaces { get; set; }         // navigation property
        public List<EditCloven> EditClovens { get; set; }           // navigation property
    }
}
