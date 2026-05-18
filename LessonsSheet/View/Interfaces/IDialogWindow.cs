using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.View.Interfaces
{
    public interface IDialogWindow : IClosable
    {
        bool? DialogResult { get; set; }
    }
}
