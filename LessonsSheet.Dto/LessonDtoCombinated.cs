using LessonsSheet.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto
{
    public class LessonDtoCombinated : LessonDto
    {
        public string Content
        {
            get
            {
                return $"{Discipline}\n{Teacher.CutFIO()}";
            }
        }
    }
}
