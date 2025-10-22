namespace QuanLyDuAn.API.DTOs.Task
{
    public class CreateTaskDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public int? AssigneeId { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; } // Ví dụ: 1=Low, 2=Medium, 3=High
        public int? MilestoneId { get; set; }
    }

    public class UpdateTaskDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public int? AssigneeId { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; }
        public int? MilestoneId { get; set; }
    }

    public class UpdateTaskStatusDto
    {
        public string Status { get; set; } // To Do, In Progress, Done
    }

    public class TaskDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
        public int? AssigneeId { get; set; }
        public string? AssigneeName { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; }
        public int? MilestoneId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

