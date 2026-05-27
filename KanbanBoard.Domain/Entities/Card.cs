using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Domain.Entities
{
    public class Card
    {
        public int Id { get; set; }
        public int ColumnId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Priority { get; set; } = 1;
        public int Position { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Column Column { get; set; } = null!;
    }
}