using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;


namespace Syncfusion.EJ2.FileManager.Base
{
    public class FileManagerDirectoryContent
    {
        public string Path { get; set; } = default!;

        public string Action { get; set; } = default!;

        public string NewName { get; set; } = default!;

        public string[] Names { get; set; } = default!;

        public string Name { get; set; } = default!;

        public long Size { get; set; }

        public string PreviousName { get; set; } = default!;

        public DateTime DateModified { get; set; }

        public DateTime DateCreated { get; set; }

        public bool HasChild { get; set; }

        public bool IsFile { get; set; }

        public string Type { get; set; } = default!;

        public string Id { get; set; } = default!;

        public string FilterPath { get; set; } = default!;

        public string FilterId { get; set; } = default!;

        public string ParentId { get; set; } = default!;

        public string TargetPath { get; set; } = default!;

        public string[] RenameFiles { get; set; } = default!;

        public IList<IFormFile> UploadFiles { get; set; } = default!;

        public bool CaseSensitive { get; set; }

        public string SearchString { get; set; } = default!;

        public bool ShowHiddenItems { get; set; }

        public bool ShowFileExtension { get; set; }

        public FileManagerDirectoryContent[] Data { get; set; } = default!;

        public FileManagerDirectoryContent TargetData { get; set; } = default!;

        public AccessPermission Permission { get; set; } = default!;
    }
}