using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto.StorageDtos
{
    public class SheetInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public bool IsEven { get; set; }
        public bool IsReplaced { get; set; }
        public DateTime ActualEditDate { get; set; }
    }
}
