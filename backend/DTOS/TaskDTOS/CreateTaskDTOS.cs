using WebApplication1.Models.Enums;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Validations;

namespace WebApplication1.DTOS.TaskDTOS
{
    public class CreateTaskDTO
    {
        [Required]
        [StringLength(300, ErrorMessage = "Task name cannot exceed 300 characters.")]
        public string TaskName { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        [Required]
        [DueDate(ErrorMessage = "Due date must be between today and one year from today.")]
        public DateOnly DueDate { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        [EnumDataType(typeof(TaskPriority))]
        public TaskPriority? Priority { get; set; }

        [Required]
        [EnumDataType(typeof(TaskState))]
        public TaskState? Status { get; set; }

        // Admins can use this to assign tasks to another user.
        public string? UserId { get; set; }
    }
}