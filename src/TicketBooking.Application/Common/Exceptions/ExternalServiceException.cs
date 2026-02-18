using System;
using System.Collections.Generic;
using System.Text;

namespace TicketBooking.Application.Common.Exceptions
{
    public class ExternalServiceException : AppException
    {
        public ExternalServiceException(string serviceName)
            : base($"{serviceName} is currently unavailable.",
                   ErrorCodes.ExternalServiceError,
                   503)
        {
        }
    }
}
