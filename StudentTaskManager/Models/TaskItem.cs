using System;
using System.ComponentModel.DataAnnotations;

namespace StudentTaskManager.Models
{
    public class TaskItem
    {
        [Key]
        public int TaskItemId { get; set; }

        [Required(ErrorMessage ="Title cannot be empty")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Description { get; set; }

        [Display(Name ="Due date")]
        public DateTime? DueDate { get; set; }
        public  bool IsComplete { get; set; }

    }
}
