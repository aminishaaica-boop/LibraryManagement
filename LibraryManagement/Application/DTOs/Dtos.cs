namespace LibraryManagement.Application.DTOs
{
    public class UserCreateDto
    {
        public string Name { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class UserLoginDto
    {
        public string Name { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class IssueCreateDto
    {
        public string StudentName { get; set; } = "";
        public string StudentId { get; set; } = "";
        public string BookName { get; set; } = "";
        public string AuthorName { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }

    public class IssueDto : IssueCreateDto
    {
        public int Id { get; set; }
    }
}