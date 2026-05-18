using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto.StorageDtos
{
    public class ReplaceDto
    {
        public int ReplaceGroup { get; set; }

        public string Discipline { get; set; }
        public string Teacher { get; set; }
        public string Cabinet { get; set; }

        public string SecondDiscipline { get; set; }
        public string SecondTeacher { get; set; }
        public string SecondCabinet { get; set; }
    }
}
