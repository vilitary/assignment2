using GalleryBusiness.Models;

namespace Assignment_2;

public class AppState
{
    public User? CurrentUser { get; set; }
    public Session? CurrentSession { get; set; }

    public bool IsLoggedIn => CurrentUser != null && CurrentSession != null;
    public bool IsAdmin => CurrentUser?.Role == "Admin";
    public bool IsStudent => CurrentUser?.Role == "Student";

    public void Clear()
    {
        CurrentUser = null;
        CurrentSession = null;
    }
}