using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Core.Enum;

namespace TaskFlow.Core.Entities
{
    public class ProjectMember : BaseEntity
    {
        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = new Project();

        public Guid UserId { get; set; }
        public User User { get; set; } = new User();

        public ProjectRole Role { get; set; }  // Member, Manager, Admin

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }

}
