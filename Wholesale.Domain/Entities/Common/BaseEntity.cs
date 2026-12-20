using System.ComponentModel.DataAnnotations;

namespace Wholesale.Domain.Entities.Common
{
    public abstract class BaseEntity : EntityWithNotifications
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedById { get; set; }
        public string? UpdatedById { get; set; }
    }
}
