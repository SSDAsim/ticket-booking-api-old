using System.Data;
using Dapper;
using TicketBooking.Application.Identity.DTOs;
using TicketBooking.Application.Identity.Interfaces;


namespace TicketBooking.Infrastructure.Identity.Queries
{
    public class UserQueries : IUserQueries
    {
        private readonly IDbConnection _connection;

        public UserQueries(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<UserSummaryRequest?> GetUserSummaryAsync(long userId)
        {
            var sql = @"
            SELECT 
                Id,
                Email,
                CreatedAt
            FROM identity.Users
            WHERE Id = @UserId";

            return await _connection.QueryFirstOrDefaultAsync<UserSummaryRequest>(
                sql,
                new { UserId = userId });
        }

       
    }
}
