using System.ComponentModel.DataAnnotations;

namespace StudentDemoProjectWithActivityLogger.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }

        [Required]
        public string ActionType { get; set; } = string.Empty; // e.g., "Create Student", "Update Student"

        [Required]
        public string Details { get; set; } = string.Empty; // e.g., "Student 'John Doe' (ID: 5) was created."

        public DateTime Timestamp { get; set; }

        // In a real app with authentication, you would store the user's ID or name.
        public string? UserName { get; set; } = string.Empty;
    }
}
