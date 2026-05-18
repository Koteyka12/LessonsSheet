using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto.Settings
{
    public class SettingsGroup
    {
        public string CategoryKey { get; set; }
        public string CategoryName { get; set; }
        public List<Setting> Settings { get; set; }
    }
}
