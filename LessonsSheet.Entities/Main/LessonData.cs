using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Entities.Main
{
    public class LessonData : BaseEntity
    {
        public Guid? DisciplineId { get; set; }         // foreign key
        public Discipline Discipline { get; set; }      // navigation property

        public Guid? TeacherId { get; set; }            // foreign key
        public Teacher Teacher { get; set; }            // navigation property

        public Guid? CabinetId { get; set; }            // foreign key
        public Cabinet Cabinet { get; set; }            // navigation property


        public List<EditLesson> EditLessons { get; set; }                       // navigation property
        public List<EditReplace> EditReplaces { get; set; }         // navigation property
        public List<EditCloven> EditClovens { get; set; }           // navigation property
    }
}
