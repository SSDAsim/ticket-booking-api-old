using Microsoft.AspNetCore.Mvc;

namespace TicketBooking.API.Common
{
    public static class ControllerExtensions
    {
        public static IActionResult ApiOk<T>(
            this ControllerBase controller,
            T data,
            string message = "Success")
        {
            var response = ApiResponse<T>.Ok(
                data,
                message,
                controller.HttpContext.TraceIdentifier);

            return controller.Ok(response);
        }

        public static IActionResult ApiCreated<T>(
            this ControllerBase controller,
            T data,
            string message = "Created")
        {
            var response = ApiResponse<T>.Ok(
                data,
                message,
                controller.HttpContext.TraceIdentifier);

            return controller.StatusCode(201, response);
        }
    }

}
