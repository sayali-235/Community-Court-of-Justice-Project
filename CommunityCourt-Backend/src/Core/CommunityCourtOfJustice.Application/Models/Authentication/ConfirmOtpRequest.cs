using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Models.Authentication
{
    public class ConfirmOtpRequest
    {
        public required string Email { get; set; }
        public  required string Otp { get; set; }
    }
}
