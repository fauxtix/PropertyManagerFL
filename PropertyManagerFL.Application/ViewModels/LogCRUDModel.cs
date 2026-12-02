
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.Application
{
    public class LogCRUDModel
    {
        public int Id { get; set; }
        public string TableName { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public OpcaoCRUD Action { get; set; } = default!;
    }
}
