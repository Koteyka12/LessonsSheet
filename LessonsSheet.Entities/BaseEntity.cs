using System;
using System.ComponentModel.DataAnnotations;

namespace LessonsSheet.Entities
{
    public class BaseEntity
    {
        [Required]
        public Guid Id { get; set; }

        //public abstract void
    }
}
