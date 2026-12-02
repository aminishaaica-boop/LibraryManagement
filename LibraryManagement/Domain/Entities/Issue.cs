namespace LibraryManagement.Domain.Entities
{
    public class Issue
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string BookName { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}