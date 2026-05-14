using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Core.Entities
{
    public class Board : BaseEntity
    {
        public string? Name { get; set; }
        public int Order { get; set; }
        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = new Project();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }

}
