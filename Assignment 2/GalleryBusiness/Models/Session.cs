namespace GalleryBusiness.Models;

public class Session
{
    public string SessionID { get; set; } = Guid.NewGuid().ToString();
    public int UserID { get; set; }
    public User? User { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}