using LessonsSheet.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Dto
{
    public class NotificationDto
    {
        /// <summary> Краткое описание уведомления </summary>
        public NotificationTypes Type { get; set; }

        /// <summary> Краткое описание уведомления </summary>
        public string Title { get; set; }

        /// <summary> День недели источника уведомления </summary>
        public WeekDays? WeekDay { get; set; }

        /// <summary> Номер урока источника уведомления </summary>
        public int? OrderNumber { get; set; }

        /// <summary> Тип данных колонки источника уведомления </summary>
        public DataContexts? ColumnType {get;set;}

        /// <summary> Развёрнутое описание уведомления </summary>
        public string Description { get; set; }
    }
}
