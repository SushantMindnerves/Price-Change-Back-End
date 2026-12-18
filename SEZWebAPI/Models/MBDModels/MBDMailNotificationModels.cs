using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models.MBDModels
{
    public class MBDMailNotificationModels
    {
        public string MailSubject { get; set; }
        public string Mailbody { get; set; }
        public string MailCc { get; set; }
        public string MailTo { get; set; }
    }
}