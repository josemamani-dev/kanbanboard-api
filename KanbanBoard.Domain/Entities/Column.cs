using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Domain.Entities
{
    public class Column
    {
        public int Id { get; set; }
        public int BoardId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "#6366f1";
        public int Position { get; set; }

        public Board Board { get; set; } = null!;
        public ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}