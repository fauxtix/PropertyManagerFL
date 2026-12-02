using System;
using System.Collections.Generic;
using System.Linq;
#if EJ2_DNX
using System.Web;
#else
using Microsoft.AspNetCore.Http;
#endif

namespace Syncfusion.EJ2.FileManager.Base
{
    public class FileManagerParams
    {
        public string Name { get; set; } = default!;

        public string[] Names { get; set; } = default!;

        public string Path { get; set; } = default!;

        public string TargetPath { get; set; } = default!;

        public string NewName { get; set; } = default!;

        public object Date { get; set; } = default!;
#if EJ2_DNX
        public IEnumerable<System.Web.HttpPostedFileBase> FileUpload { get; set; } = default!;
#else
        public IEnumerable<IFormFile> FileUpload { get; set; } = default!;

#endif
        public string[] ReplacedItemNames { get; set; } = default!;
    }
}