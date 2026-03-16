namespace GalleryBusiness.Models;

public class User
{
    public int ID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // hashed
    public string Role { get; set; } = "Student";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}