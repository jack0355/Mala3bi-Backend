using Mala3bi.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mala3bi.Core.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string GoogleSubject { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? PictureURL { get; set; }
        public UserRole Role { get; set; } = UserRole.Player;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;


    }
}
