using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models.Chat
{
    public class UserConnection
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public string ConnectionId { get; set; }
    }
}
