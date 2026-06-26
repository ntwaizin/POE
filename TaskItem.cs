using System;

namespace POE
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; }

        public string DisplayStatus => IsCompleted ? "✅ Completed" : "⏳ Pending";
        public string DisplayIcon => IsCompleted ? "✅" : "⏳";
    }
}