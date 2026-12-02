namespace PropertyManagerFL.Application.ViewModels.Logins
{
    public class LoginLogVM
    {
        public string UserId { get; set; } = default!;
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
        public string SessionId { get; set; } = default!;
        public string UserEmail { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string UserRole { get; set; } = default!;
    }
}
