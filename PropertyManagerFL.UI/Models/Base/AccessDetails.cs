using System;
using System.Collections.Generic;
using System.Linq;
#if EJ2_DNX
using System.Web;
#endif

namespace Syncfusion.EJ2.FileManager.Base
{
    public class AccessDetails
    {
        public string Role { get; set; } = default!;
        public IEnumerable<AccessRule> AccessRules { get; set; } = default!;
    }

    public class AccessRule
    {
        public Permission Copy { get; set; } = default!;
        public Permission Download { get; set; } = default!;
        public Permission Write { get; set; } = default!;
        public string Path { get; set; } = default!;
        public Permission Read { get; set; } = default!;
        public string Role { get; set; } = default!;
        public Permission WriteContents { get; set; } = default!;
        public Permission Upload { get; set; } = default!;
        public bool IsFile { get; set; }
        public string Message { get; set; } = default!;
    }
    public enum Permission
    {
        Allow,
        Deny
    }
}