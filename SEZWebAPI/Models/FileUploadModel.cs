using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class FileUploadModel
    {
        public long RequestId { get; set; }

        public string FileName { get; set; }

        public string ContentType { get; set; }

        public string CreatedBy { get; set; }

    }
}