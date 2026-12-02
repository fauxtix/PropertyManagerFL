namespace PropertyManagerFL.Application.ViewModels.Audit
{
    public class AuditModel
    {
        public int AuditId { get; set; }
        public string Area { get; set; } = default!;
        public string ControllerName { get; set; } = default!;
        public string ActionName { get; set; } = default!;
        public string RoleId { get; set; } = default!;
        public string LangId { get; set; } = default!;
        public string IpAddress { get; set; } = default!;
        public string IsFirstLogin { get; set; } = default!;
        public string LoggedInAt { get; set; } = default!;
        public string LoggedOutAt { get; set; } = default!;
        public string LoginStatus { get; set; } = default!;
        public string PageAccessed { get; set; } = default!;
        public string SessionId { get; set; } = default!;
        public string UrlReferrer { get; set; } = default!;
        public string UserId { get; set; } = default!;
    }
}