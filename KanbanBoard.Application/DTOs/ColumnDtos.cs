namespace KanbanBoard.Application.DTOs
{
    public class ColumnCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "#6366f1";
    }

    public class ColumnUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "#6366f1";
    }

    public class ColumnResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Position { get; set; }
        public List<CardResponseDto> Cards { get; set; } = new();
    }

    public class ColumnPositionDto
    {
        public int Id { get; set; }
        public int Position { get; set; }
    }
}