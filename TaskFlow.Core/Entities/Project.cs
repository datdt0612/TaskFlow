using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Core.Entities
{
    public class Project : BaseEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public Guid OwnerId { get; set; }
        public User Owner { get; set; } = new User();
        public ICollection<Board> Boards { get; set; } = new List<Board>();
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }

}
