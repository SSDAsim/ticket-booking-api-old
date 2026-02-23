# ticket-booking-app

## Dependency Graph (Correct Direction)

- API → Application → Domain  
- API → Infrastructure → Domain  
- Application → Domain  
- Infrastructure → Domain  
- Domain → (Nothing)



##Migration
- dotnet tool install --global dotnet-ef
- dotnet ef migrate
- dotnet ef migrations add InitialCreate --project src/TicketBooking.Infrastructure --startup-project src/TicketBooking.API --output-dir Data/Migrations
- dotnet ef database update --project src/TicketBooking.Infrastructure --startup-project src/TicketBooking.API