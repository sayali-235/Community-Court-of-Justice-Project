using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Models.Mail
{
    public class TemplatedEmailRequest
    {
        public string To { get; set; }
        public string TemplateName { get; set; }
        public Dictionary<string, string> Placeholders { get; set; }
    }
}
