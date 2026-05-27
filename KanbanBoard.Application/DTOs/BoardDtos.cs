namespace KanbanBoard.Application.DTOs
{
    public class BoardCreateDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class BoardUpdateDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class BoardResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ColumnCount { get; set; }
        public int CardCount { get; set; }
    }
}