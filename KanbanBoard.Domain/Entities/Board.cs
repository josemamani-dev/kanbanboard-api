using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Domain.Entities
{
    public class Board
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
        public ICollection<Column> Columns { get; set; } = new List<Column>();
    }
}