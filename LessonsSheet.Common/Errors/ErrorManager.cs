using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Common.Errors
{
    public static class ErrorManager
    {
        public static void SimpleError(string message)
        {
            throw new Exception(message);
        }

        public static void FatalError(string message)
        {
            throw new Exception(message);
        }

        public static void DatabaseError(DbErrors type, string description)
        {
            string message = "";
            switch(type)
            {
                case DbErrors.ItemNotFound:
                    message = "Объект не найден в базе данных";
                    break;
            }
            throw new Exception($"{message}: {description}");
        }
    }
}
