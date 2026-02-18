using System.Data;


namespace TicketBooking.Infrastructure.Common
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
