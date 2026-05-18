using LessonsSheet.Entities;
using LessonsSheet.Entities.Main;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto.StorageDtos
{
    public class SheetDto
    {
        public SheetInfoDto SheetInfo { get; set; }

        public List<LessonData> LessonDatas { get; set; }

        public List<EditLesson> Lessons { get; set; }

        public List<EditReplace> Replaces { get; set; }

        public List<EditCloven> Clovens { get; set; }
    }
}
