using System;

namespace Syncfusion.EJ2.FileManager.Base
{
    public class FileDetails
    {
        public string Name { get; set; } = default!;
        public string Location { get; set; } = default!;
        public bool IsFile { get; set; }
        public string Size { get; set; } = default!;
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
        public bool MultipleFiles { get; set; }
        public AccessPermission Permission { get; set; } = default!;
    }
}
