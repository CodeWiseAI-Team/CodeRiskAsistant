using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class ChatSession
    {
        [Key]
        public Guid SessionId { get; set; }
        public Guid UserId { get; set; }
        public Guid? ProjectId { get; set; }
        public Project? Project { get; set; } = null!;
        public DateTime CreatedAt {  get; set; }= DateTime.UtcNow;
        public AppUser User { get; set; } = null!;
        public ICollection<ChatMessage> Messages { get; set; }= new List<ChatMessage>();
        
    }
}
