using LessonsSheet.Entities.Main;
using System;
using System.Collections.Generic;

namespace LessonsSheet.Entities.Storage
{
    public class Sheet : BaseEntity
    {
        public string Name { get; set; }

        public DateTime DateStart { get; set; }

        public DateTime DateEnd { get; set; }

        public bool IsEven { get; set; }

        public bool IsReplaced { get; set; }    

        public DateTime ActualEditDate { get; set; }


        public List<EditLesson> EditLessons { get; set; }
    }
}
