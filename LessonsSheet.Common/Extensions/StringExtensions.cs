using System;

namespace LessonsSheet.Common.Extensions
{
    public static class StringExtensions
    {
        /// <summary> Возвращает true, если строка не null и не пустая </summary>
        public static bool HasValue(this string str)
        {
            return !string.IsNullOrEmpty(str);
        }

        /// <summary> Возвращает копию строки в нижнем регистре и без пробелов. Удобно для проверки фактического содержания текста. </summary>
        public static string Meaningful(this string str)
        {
            return str.ToLowerInvariant().Replace(" ", "");
        }

        /// <summary> Возвращает "Фамилия Имя Отчество" сокращенное до "Фамилия И. О." </summary>
        public static string CutFIO(this string str)
        {
            if (!str.HasValue())
                return str;

            var parts = str.Split(" ");
            if(parts.Length > 1)
            {
                for(int i = 1; i < parts.Length; i++)
                {
                    parts[i] = $"{parts[i].Substring(0, 1).ToUpper()}.";
                }
                str = String.Join(" ", parts);
            }
            
            return str;
        }
    }
}
