using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public enum RequestStatus
    {
        Draft =1,
        Submitted =2,
        Processing = 3,
        Succeeded =4,
        Failed = 5
    }
}
