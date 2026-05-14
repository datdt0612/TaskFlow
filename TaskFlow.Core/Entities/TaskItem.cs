using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Core.Enum;

namespace TaskFlow.Core.Entities
{
    public class TaskItem : BaseEntity
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Priority Priority { get; set; }  // Low/Medium/High
        public DateTime? DueDate { get; set; }
        public Guid BoardId { get; set; }
        public Board Board { get; set; } = new Board();
        public Guid? AssigneeId { get; set; }
        public User Assignee { get; set; } = new User();
    }

}
