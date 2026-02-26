using FluentValidation;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Threading.Tasks;
using TicketBooking.Application.Booking.LoyaltyPoints.DTOs;
using TicketBooking.Application.Booking.LoyaltyPoints.Interfaces;
using TicketBooking.Application.Booking.LoyaltyPoints.Validators;
using TicketBooking.Application.Common.Exceptions;
using TicketBooking.Domain.Booking.Entity;
using TicketBooking.Domain.Booking.Repositories;

namespace TicketBooking.Application.Booking.LoyaltyPoints
{
    public class LoyaltyPointService : ILoyaltyPointService
    {
        private readonly ILoyaltyPointRepository _loyaltyPointRepository;
        private readonly IValidator<AddLoyaltyPointsRequest> _validator;

        public LoyaltyPointService(ILoyaltyPointRepository loyaltyPointRepository, IValidator<AddLoyaltyPointsRequest> validator)
        {
            _loyaltyPointRepository = loyaltyPointRepository;
            _validator = validator;
        }
        public async Task<AddLoyaltyPointsRequest> AddLoyaltyPointsRequestAsync(AddLoyaltyPointsRequest request)
        {

            // Validation Check , point >= 0, ticketId > 0
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                throw new TicketBooking.Application.Common.Exceptions.ValidationException(errors);
            }

            // check if record already exists 
            var alreadyExists = await _loyaltyPointRepository.ExistsByTicketIdAsync(request.TicketId);

            // uncomment this code after merge, DuplicateException will be there after merge
            if (alreadyExists)
            {
                Console.WriteLine("TicketId already exists");
                //throw new DuplicateException($"TicketId '{request.TicketId}' already Exist.");
            }

            // Map DTO to Domain Entity
            var entity = new LoyaltyPoint
            {
                TicketId = request.TicketId,
                Points = request.Points,
                IsActive = request.IsActive,
            };

            // save using repository 
            var addedEntity = await _loyaltyPointRepository.AddAsync(entity);

            /// RESPONSE DTO

            // Map back to dto 
            return new AddLoyaltyPointsRequest
            {
                TicketId = addedEntity!.TicketId,
                Points = addedEntity.Points,
                IsActive = addedEntity.IsActive
            };
        }

        public async Task DeleteAsync(long id)
        {
            var existing = await _loyaltyPointRepository.GetByIdAsync(id);

            if (existing == null)
            {
                throw new NotFoundException("Loyalty Point", id);
            }

            await _loyaltyPointRepository.DeleteAsync(existing);


            // response dto 
        }

        // Get All Loyalty Points
        public async Task<IEnumerable<LoyaltyPointsResponse>> GetAllAsync()
        {
            var entities = await _loyaltyPointRepository.GetAllAsync();

            if(entities == null || !entities.Any())
            {
                return Enumerable.Empty<LoyaltyPointsResponse>();
            }

            // map data 
            var result = entities.Select(x => new LoyaltyPointsResponse
            {
                Id = x.Id,
                TicketId = x.TicketId,
                Points = x.Points,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt

            });

            return result;
        }

        public async Task<AddLoyaltyPointsRequest> UpdateLoyaltyPointsAsync(long id, UpdateLoyaltyPointsRequest request)
        {

            // Get the record 
            var existing = await _loyaltyPointRepository.GetByIdAsync(id);

            // throw null exception
            if(existing == null)
            {
                throw new NotFoundException("Loyalty Points",id);
            }

                // update fields
                existing.Points = request.Points;
                existing.IsActive = request.IsActive;
                existing.ModifiedAt = DateTime.UtcNow;

                // save
                await _loyaltyPointRepository.UpdateAsync(existing);

            // map data 
            return new AddLoyaltyPointsRequest
            {
                TicketId = existing.TicketId,
                Points = existing.Points,
                IsActive = existing.IsActive
            };

        }
    }
}
