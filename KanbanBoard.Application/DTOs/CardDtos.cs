namespace KanbanBoard.Application.DTOs
{
    public class CardCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Priority { get; set; } = 1;
        public DateTime? DueDate { get; set; }
    }

    public class CardUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Priority { get; set; } = 1;
        public DateTime? DueDate { get; set; }
    }

    public class CardResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Priority { get; set; }
        public int Position { get; set; }
        public DateTime? DueDate { get; set; }
        public int ColumnId { get; set; }
    }

    public class CardMoveDto
    {
        public int ColumnId { get; set; }
        public int Position { get; set; }
    }

    public class CardPositionDto
    {
        public int Id { get; set; }
        public int ColumnId { get; set; }
        public int Position { get; set; }
    }
}